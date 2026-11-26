using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Game.Logic.Phy.Maps;
using Game.Logic.Phy.Object;
using SqlDataProvider.Data;

namespace Game.Logic.PvEBot
{
    /// <summary>Resultado de uma trajetória de tiro resolvida</summary>
    public class ShotSolution
    {
        public int Direction { get; set; }

        // Ângulo "cru", exatamente na convenção que Living.ShootImp espera (cos/sin direto, sem
        // parâmetro de direção separado) - é o mesmo valor que Living.GetShootForceAndAngle
        // devolve e que Player.Shoot(x,y,force,angle) manda pro servidor.
        public int Angle { get; set; }

        // Força "crua" (unidade de velocidade inicial da bola), NÃO é uma porcentagem 0-100.
        // O cliente real (flashbaseSrc/src/game/model/Player.as: FORCE_MAX = 2000) usa até 2000,
        // e Living.GetShootForceAndAngle também limita a 2000 - por isso o bot só acertava alvos
        // bem próximos antes: a busca antiga limitava a força em no máximo 100.
        public int Force { get; set; }

        public double Score { get; set; }
        public bool IsValid { get; set; }

        // Ponto de impacto (onde a bola parou de voar) e alguns pontos amostrados do caminho,
        // preenchidos só pra diagnóstico/log (@bot trajeto, @bot mira). Não afeta o tiro em si.
        public int ImpactX { get; set; }
        public int ImpactY { get; set; }
        public List<Point> PathSample { get; set; }

        public ShotSolution(int direction, int angle, int force)
        {
            Direction = direction;
            Angle = angle;
            Force = force;
            IsValid = true;
        }
    }

    /// <summary>
    /// Cálculo de trajetória para bots. Em vez de tentar "adivinhar" força/ângulo testando uma
    /// grade de combinações (o que só alcançava alvos pertinho, porque a força testada ia até
    /// 100 - muito abaixo do máximo real de 2000), usa o MESMO resolvedor analítico que o motor
    /// já usa pra toda a IA de NPC/chefe (Living.GetShootForceAndAngle / ComputeVx / ComputeVy em
    /// Game.Logic.Phy.Object.Living), que calcula força+ângulo exatos pra acertar um ponto (x,y)
    /// dado um tempo de voo. Isso garante que o bot alcança qualquer alvo que o próprio jogo
    /// considera alcançável, do mesmo jeito que os monstros já acertam o jogador à distância.
    /// </summary>
    public class BotTrajectory
    {
        // Mesmo passo de tempo usado pelo motor real para mover a bomba a cada tick
        // (Game.Logic.Phy.Object.SimpleBomb.StartMoving chama CompleteNextMovePoint(0.04f)).
        private const float TimeStep = 0.04f;

        // 500 * 0.04s = 20s de voo simulado, bem acima do tempo de vida real de uma bomba.
        private const int MaxSteps = 500;

        // Tempos de voo candidatos, no mesmo esquema usado por Living.GetShootForceAndAngle
        // (tenta de "time" até 4s, em passos de 0.6s, e usa o primeiro que dá uma força válida).
        private const float StartTime = 1.0f;
        private const float MaxTime = 4.0f;
        private const float TimeStepSearch = 0.6f;

        // Força máxima real (flashbaseSrc/src/game/model/Player.as: FORCE_MAX = 2000, e é o mesmo
        // limite usado dentro de Living.GetShootForceAndAngle).
        private const double MaxForce = 2000.0;

        // O tiro não sai do centro/pé do personagem. O cliente real usa GamePlayer._ballpos =
        // new Point(30, -20) (flashbaseSrc/src/game/objects/GamePlayer.as) como offset local do
        // cano da arma a partir do corpo, e Living.GetShootPoint() no servidor faz o mesmo ajuste
        // (X ± 30, Y - 20 dependendo da direção). Sem esse offset a bola nascia praticamente em
        // cima do pé do atirador.
        private const int MuzzleForwardOffset = 30;
        private const int MuzzleUpOffset = 20;

        private static void GetMuzzlePoint(Living shooter, int direction, out double x, out double y)
        {
            x = shooter.X + MuzzleForwardOffset * direction;
            y = shooter.Y - MuzzleUpOffset;
        }

        /// <summary>
        /// Ponto de saída do tiro (mesmo offset usado no cálculo) pra quem for chamar
        /// Living.Shoot(x, y, force, angle) de verdade - tem que ser o MESMO ponto usado aqui,
        /// senão o tiro real sai de um lugar diferente do que foi calculado.
        /// </summary>
        public static Point GetMuzzlePoint(Living shooter, int direction)
        {
            GetMuzzlePoint(shooter, direction, out double x, out double y);
            return new Point((int)x, (int)y);
        }

        /// <summary>
        /// Resolve a força e o ângulo exatos pra acertar o alvo, usando a mesma física analítica
        /// (Living.ComputeVx/ComputeVy) que o motor já usa pra IA de NPC. Retorna null só quando
        /// nenhum tempo de voo candidato dá uma solução válida (alvo realmente fora de alcance,
        /// força passaria de 2000).
        /// </summary>
        public static ShotSolution SolveShot(Living shooter, Living target, Map map, BallInfo ball)
        {
            if (shooter == null || target == null || map == null || ball == null)
                return null;

            int direction = (target.X > shooter.X) ? 1 : -1;
            GetMuzzlePoint(shooter, direction, out double ox, out double oy);

            double dx = target.X - ox;
            double dy = target.Y - oy;

            float mass = Math.Max(1, ball.Mass);
            float af = map.airResistance * ball.DragIndex;
            float gf = map.gravity * ball.Weight * mass;
            float wf = map.wind * ball.Wind;

            for (float t = StartTime; t <= MaxTime; t += TimeStepSearch)
            {
                double vx = Living.ComputeVx(dx, mass, af, wf, t);
                double vy = Living.ComputeVy(dy, mass, af, gf, t);

                // Precisa subir (vy<0, Y cresce pra baixo) e ir na direção certa.
                if (vy >= 0.0 || vx * direction <= 0.0)
                    continue;

                double speed = Math.Sqrt(vx * vx + vy * vy);
                if (speed >= MaxForce)
                    continue;

                int force = (int)speed;
                int angle = (int)(Math.Atan2(vy, vx) * 180.0 / Math.PI);

                var shot = new ShotSolution(direction, angle, force) { Score = 100.0 };
                TraceShot(shooter, shot, map, ball);
                return shot;
            }

            return null;
        }

        /// <summary>
        /// Re-simula o tiro já escolhido, guardando o caminho percorrido (amostrado a cada ~10
        /// passos = 0.4s) e o ponto de impacto final, só pra diagnóstico/log (@bot trajeto,
        /// @bot mira). Usa exatamente a mesma integração de Euler do motor real
        /// (Game.Logic.Phy.Maths.EulerVector.ComputeOneEulerStep) e a mesma fórmula de
        /// velocidade inicial de Living.ShootImp (cos/sin do ângulo cru, sem multiplicar por
        /// direção - a direção já está embutida no sinal do ângulo).
        /// </summary>
        private static void TraceShot(Living shooter, ShotSolution shot, Map map, BallInfo ball)
        {
            try
            {
                double rad = shot.Angle * Math.PI / 180.0;
                double vx = Math.Cos(rad) * shot.Force;
                double vy = Math.Sin(rad) * shot.Force;

                GetMuzzlePoint(shooter, shot.Direction, out double x, out double y);

                float mass = Math.Max(1, ball.Mass);
                float gf = map.gravity * ball.Weight * mass;
                float wf = map.wind * ball.Wind;
                float arf = map.airResistance * ball.DragIndex;

                var path = new List<Point> { new Point((int)x, (int)y) };

                for (int step = 0; step < MaxSteps; step++)
                {
                    double ax = (wf - arf * vx) / mass;
                    vx += ax * TimeStep;
                    x += vx * TimeStep;

                    double ay = (gf - arf * vy) / mass;
                    vy += ay * TimeStep;
                    y += vy * TimeStep;

                    if (x < 0 || x > map.Bound.Width || y > map.Bound.Height)
                        break;

                    int ix = (int)x;
                    int iy = (int)y;
                    if (iy >= 0 && ix >= 0 && ix < map.Bound.Width && iy < map.Bound.Height)
                    {
                        if (!map.IsEmpty(ix, iy))
                            break;
                    }
                    else
                    {
                        break;
                    }

                    if (step % 10 == 0)
                        path.Add(new Point(ix, iy));
                }

                path.Add(new Point((int)x, (int)y));
                shot.ImpactX = (int)x;
                shot.ImpactY = (int)y;
                shot.PathSample = path;
            }
            catch
            {
                shot.PathSample = null;
            }
        }

        /// <summary>Formata o caminho de um tiro como texto simples pra log/print ("x,y -> x,y -> ...")</summary>
        public static string FormatPath(ShotSolution shot)
        {
            if (shot?.PathSample == null || shot.PathSample.Count == 0)
                return "(sem trajetória registrada)";

            var sb = new StringBuilder();
            for (int i = 0; i < shot.PathSample.Count; i++)
            {
                if (i > 0) sb.Append(" -> ");
                sb.Append('(').Append(shot.PathSample[i].X).Append(',').Append(shot.PathSample[i].Y).Append(')');
            }
            return sb.ToString();
        }
    }
}
