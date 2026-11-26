package hallIcon
{
   public class HallEventRoutes
   {
      public static function label(type:String) : String
      {
         switch(type)
         {
            case HallIconType.EXPBLESSED: return "Bônus EXP";
            case HallIconType.VIPLVL: return "VIP";
            case HallIconType.WONDERFULPLAY: return "Competições";
            case HallIconType.EVERYDAYACTIVITY: return "Atividades diárias";
            case HallIconType.ACTIVITY: return "Atividades";
            case HallIconType.WANTSTRONG: return "Chefe mundial II";
            case HallIconType.FIRSTRECHARGE: return "Primeira recarga";
            case HallIconType.WORLDBOSSENTRANCE1: return "Chefe mundial I";
            case HallIconType.WORLDBOSSENTRANCE4: return "Chefe mundial IV";
            case HallIconType.LEAGUE: return "Liga";
            case HallIconType.CAMP: return "Acampamento";
            case HallIconType.RINGSTATION: return "Estação de anéis";
            case HallIconType.BATTLE: return "Batalha";
            case HallIconType.SEVENDOUBLE: return "Sete duplos";
            case HallIconType.TRANSNATIONAL: return "Internacional";
            case HallIconType.FIGHTFOOTBALLTIME: return "Futebol";
            case HallIconType.CONSORTIABATTLE: return "Batalha de guildas";
            case HallIconType.LITTLEGAMENOTE: return "Minijogos";
            case HallIconType.WelfareCenterIcon: return "Benefícios";
            case HallIconType.FLOWERGIVING: return "Flores";
            case HallIconType.BURIED: return "Enterrado";
            case HallIconType.CATCHBEAST: return "Captura de feras";
            case HallIconType.PYRAMID: return "Pirâmide";
            case HallIconType.SUPERWINNER: return "Super vencedor";
            case HallIconType.LUCKSTAR: return "Estrela da sorte";
            case HallIconType.GROWTHPACKAGE: return "Pacote de evolução";
            case HallIconType.DICE: return "Dados";
            case HallIconType.ACCUMULATIVE_LOGIN: return "Login acumulado";
            case HallIconType.GUILDMEMBERWEEK: return "Guilda semanal";
            case HallIconType.LANTERNRIDDLES: return "Enigmas";
            case HallIconType.NEWCHICKENBOX: return "Caixa de galinha";
            case HallIconType.LEFTGUNROULETTE: return "Roleta de armas";
            case HallIconType.GROUPPURCHASE: return "Compra em grupo";
            case HallIconType.LUCKSTONE: return "Pedra da sorte";
            case HallIconType.MYSTERIOUROULETTE: return "Roleta misteriosa";
            case HallIconType.SYAH: return "Syah";
            case HallIconType.TREASUREHUNTING: return "Caça ao tesouro";
            case HallIconType.OLDPLAYERREGRESS: return "Retorno de jogador";
            case HallIconType.LIMITACTIVITY: return "Eventos especiais";
            case HallIconType.LIGHTROAD: return "Caminho da luz";
            case HallIconType.SEVENDAYTARGET: return "Metas de 7 dias";
            case HallIconType.GODSROADS: return "Caminho dos deuses";
            case HallIconType.ENTERTAINMENT: return "Diversão";
            case HallIconType.SALESHOP: return "Loja de ofertas";
            case HallIconType.KINGDIVISION: return "Divisão real";
            case HallIconType.CHICKACTIVATION: return "Ativação iniciante";
            case HallIconType.DDPLAY: return "DDPlay";
            case HallIconType.BOGUADVENTURE: return "Aventura Bogu";
            case HallIconType.TREASUREPUZZLE: return "Quebra-cabeça";
            case HallIconType.ESCORT: return "Escolta";
            case HallIconType.WITCHBLESSING: return "Bênção da bruxa";
            case HallIconType.WORSHIPTHEMOON: return "Culto à lua";
            case HallIconType.FOODACTIVITY: return "Evento de comida";
            case HallIconType.HALLOWEEN: return "Halloween";
            case HallIconType.RESCUE: return "Resgate";
            case HallIconType.CATCHINSECT: return "Captura de insetos";
            case HallIconType.MAGPIEBRIDGE: return "Ponte das pegas";
            case HallIconType.CLOUDBUYLOTTERY: return "Loteria coletiva";
            case HallIconType.TREASURELOST: return "Tesouro perdido";
            case HallIconType.HAPPYRECHARGE: return "Recarga feliz";
            case HallIconType.CRYPT_BOSS: return "Chefe da cripta";
            case HallIconType.GODCARD: return "Cartas divinas";
            case HallIconType.SIGNACTIVITY: return "Presença";
         }
         return type;
      }
      public static function asset(type:String) : String
      {
         switch(type)
         {
            case HallIconType.ACCUMULATIVE_LOGIN: return "assets.hallIcon.accumulativeLoginIcon";
            case HallIconType.PYRAMID: return "assets.hallIcon.pyramidIcon";
            case HallIconType.LIMITACTIVITY: return "assets.hallIcon.limitActivityIcon";
            case HallIconType.LEFTGUNROULETTE: return "assets.hallIcon.rouletteGunIcon";
            case HallIconType.LITTLEGAMENOTE: return "assets.hallIcon.littleGameNoteIcon";
            case HallIconType.CONSORTIABATTLE: return "assets.hallIcon.consortiaBattleEntryIcon";
            case HallIconType.WelfareCenterIcon: return "asset.hallIcon.welfareCenterIcon";
            case HallIconType.WORLDBOSSENTRANCE1: return "assets.hallIcon.worldBossEntrance_1";
            case HallIconType.WORLDBOSSENTRANCE4: return "assets.hallIcon.worldBossEntrance_4";
            case HallIconType.HAPPYRECHARGE: return "assets.hallIcon.happyRecharge";
            case HallIconType.SYAH: return "assets.hallIcon.syahIcon";
            case HallIconType.CRYPT_BOSS: return "asset.ddthall.cryptBoss";
            case HallIconType.NEWCHICKENBOX: return "assets.hallIcon.newChickenBoxIcon";
            case HallIconType.GODCARD: return "assets.hallIcon.godCard";
            case HallIconType.CATCHBEAST: return "asset.hallIcon.catchBeastIcon";
            case HallIconType.CHICKACTIVATION: return "assets.hallIcon.chickActivationIcon";
            case HallIconType.SIGNACTIVITY: return "assets.hallIcon.signActivity";
         }
         return null;
      }
   }
}
