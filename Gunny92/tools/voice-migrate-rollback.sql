-- ============================================================================
-- Rollback (down) da migração de voz — reversível e idempotente
-- Projeto: Gunny92 / Db_Tank41_Gunny92
--
-- O que faz:
--   Apaga APENAS as tabelas de voz criadas na migração (up):
--     VoiceGroups, VoiceUserSettings, VoiceSessions,
--     VoiceGroupMembers, VoiceGroupInvites
--
-- Ordem de remoção (ordem inversa do up, FK primeiro):
--   1. VoiceGroupInvites   (filha de VoiceGroups / usuários)
--   2. VoiceGroupMembers   (filha de VoiceGroups / usuários)
--   3. VoiceSessions       (sessões de voz, sem FK para as tabelas acima)
--   4. VoiceUserSettings   (configurações por usuário)
--   5. VoiceGroups         (tabela base dos grupos)
--
-- Reversível: este script é o par exato do "up" (migração de voz).
--   Para desfazer, basta executar este arquivo. Para refazer, reexecute o "up".
--
-- Idempotente: pode ser executado múltiplas vezes sem erro.
--   - DROP TABLE IF EXISTS não lança erro se a tabela já não existe
--     (SQL Server 2016+; fallback antigo seria IF OBJECT_ID(...) IS NOT NULL DROP TABLE,
--      mantido aqui apenas como nota — o padrão aceito é DROP TABLE IF EXISTS).
--   - Guard de banco: se o banco Db_Tank41_Gunny92 não existir, aborta sem erro
--     de USE, seguindo o mesmo padrão do script "up" (RAISERROR + RETURN).
--
-- Escopo restrito: este script NÃO toca em nenhuma outra tabela, usuário,
-- função, procedure ou dado do banco. Apenas as 5 tabelas Voice* listadas.
-- ============================================================================

SET NOCOUNT ON;
GO

IF DB_ID('Db_Tank41_Gunny92') IS NULL
BEGIN
    RAISERROR(N'Banco de dados Db_Tank41_Gunny92 não encontrado. Rollback de voz cancelado.', 16, 1);
    RETURN;
END
GO

USE Db_Tank41_Gunny92;
GO

-- Remoção em ordem inversa com FK primeiro ----------------------------------

DROP TABLE IF EXISTS dbo.VoiceGroupInvites;
DROP TABLE IF EXISTS dbo.VoiceGroupMembers;
DROP TABLE IF EXISTS dbo.VoiceSessions;
DROP TABLE IF EXISTS dbo.VoiceUserSettings;
DROP TABLE IF EXISTS dbo.VoiceGroups;

PRINT 'Rollback de voz concluído com sucesso. Tabelas Voice* removidas (se existiam).';
GO
