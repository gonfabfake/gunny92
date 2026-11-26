using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
    public class Pet_Template_Info_Info
    {
        private string m_strMessage;
        private bool m_bExistInDataBase = false;
        private int m_iTemplateID;
        private string m_strName;
        private int m_iKindID;
        private string m_strDescription;
        private string m_strPic;
        private int m_iRareLevel;
        private int m_iMP;
        private int m_iStarLevel;
        private string m_strGameAssetUrl;
        private int m_iEvolutionID;
        private int m_iID;
        private int m_iOldID;
        private int m_iOldTemplateID;

        //HighAgility
        //HighAgilityGrow
        //HighAttack
        //HighAttackGrow
        //HighBlood
        //HighBloodGrow
        //HighDamage
        //HighDamageGrow
        //HighDefence
        //HighDefenceGrow
        //HighGuard
        //HighGuardGrow
        //HighLuck
        //HighLuckGrow
        private int m_iHighAgility;
        private int m_iHighAgilityGrow;
        private int m_iHighAttack;
        private int m_iHighAttackGrow;
        private int m_iHighBlood;
        private int m_iHighBloodGrow;
        private int m_iHighDamage;
        private int m_iHighDamageGrow;
        private int m_iHighDefence;
        private int m_iHighDefenceGrow;
        private int m_iHighGuard;
        private int m_iHighGuardGrow;
        private int m_iHighLuck;
        private int m_iHighLuckGrow;


        public string Message => this.m_strMessage;

        public bool ExistInDatabase => this.m_bExistInDataBase;

        public int TemplateID
        {
            get => this.m_iTemplateID;
            set => this.m_iTemplateID = value;
        }

        public string Name
        {
            get => this.m_strName;
            set => this.m_strName = value;
        }

        public int KindID
        {
            get => this.m_iKindID;
            set => this.m_iKindID = value;
        }

        public string Description
        {
            get => this.m_strDescription;
            set => this.m_strDescription = value;
        }

        public string Pic
        {
            get => this.m_strPic;
            set => this.m_strPic = value;
        }

        public int RareLevel
        {
            get => this.m_iRareLevel;
            set => this.m_iRareLevel = value;
        }

        public int MP
        {
            get => this.m_iMP;
            set => this.m_iMP = value;
        }

        public int StarLevel
        {
            get => this.m_iStarLevel;
            set => this.m_iStarLevel = value;
        }

        public string GameAssetUrl
        {
            get => this.m_strGameAssetUrl;
            set => this.m_strGameAssetUrl = value;
        }

        public int EvolutionID
        {
            get => this.m_iEvolutionID;
            set => this.m_iEvolutionID = value;
        }

        //HighAgility
        //HighAgilityGrow
        //HighAttack
        //HighAttackGrow
        //HighBlood
        //HighBloodGrow
        //HighDamage
        //HighDamageGrow
        //HighDefence
        //HighDefenceGrow
        //HighGuard
        //HighGuardGrow
        //HighLuck
        //HighLuckGrow

        public int HighAgility
        {
            get => this.m_iHighAgility;
            set => this.m_iHighAgility = value;
        }

        public int HighAgilityGrow
        {
            get => this.m_iHighAgilityGrow;
            set => this.m_iHighAgilityGrow = value;
        }

        public int HighAttack
        {
            get => this.m_iHighAttack;
            set => this.m_iHighAttack = value;
        }

        public int HighAttackGrow
        {
            get => this.m_iHighAttackGrow;
            set => this.m_iHighAttackGrow = value;
        }

        public int HighBlood
        {
            get => this.m_iHighBlood;
            set => this.m_iHighBlood = value;
        }

        public int HighBloodGrow
        {
            get => this.m_iHighBloodGrow;
            set => this.m_iHighBloodGrow = value;
        }

        public int HighDamage
        {
            get => this.m_iHighDamage;
            set => this.m_iHighDamage = value;
        }

        public int HighDamageGrow
        {
            get => this.m_iHighDamageGrow;
            set => this.m_iHighDamageGrow = value;
        }

        public int HighDefence
        {
            get => this.m_iHighDefence;
            set => this.m_iHighDefence = value;
        }

        public int HighDefenceGrow
        {
            get => this.m_iHighDefenceGrow;
            set => this.m_iHighDefenceGrow = value;
        }

        public int HighGuard
        {
            get => this.m_iHighGuard;
            set => this.m_iHighGuard = value;
        }

        public int HighGuardGrow
        {
            get => this.m_iHighGuardGrow;
            set => this.m_iHighGuardGrow = value;
        }

        public int HighLuck
        {
            get => this.m_iHighLuck;
            set => this.m_iHighLuck = value;
        }

        public int HighLuckGrow
        {
            get => this.m_iHighLuckGrow;
            set => this.m_iHighLuckGrow = value;
        }

        public int ID
        {
            get => this.m_iID;
            set => this.m_iID = value;
        }

        public Pet_Template_Info_Info()
        {
        }

        public Pet_Template_Info_Info(int _ID, int _TemplateID)
        {
            string cmdText = "SELECT * FROM [Pet_Template_Info] WHERE 1=1 AND ID=@ID AND TemplateID=@TemplateID";
            SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
            connection.Open();
            try
            {
                SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object)_ID;
                sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object)_TemplateID;
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                if (sqlDataReader.HasRows)
                {
                    this.m_bExistInDataBase = true;
                    sqlDataReader.Read();
                    if (sqlDataReader[nameof(TemplateID)].GetType().Name != "DBNull")
                        this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof(TemplateID)].ToString());
                    if (sqlDataReader[nameof(Name)].GetType().Name != "DBNull")
                        this.m_strName = sqlDataReader[nameof(Name)].ToString();
                    if (sqlDataReader[nameof(KindID)].GetType().Name != "DBNull")
                        this.m_iKindID = Convert.ToInt32(sqlDataReader[nameof(KindID)].ToString());
                    if (sqlDataReader[nameof(Description)].GetType().Name != "DBNull")
                        this.m_strDescription = sqlDataReader[nameof(Description)].ToString();
                    if (sqlDataReader[nameof(Pic)].GetType().Name != "DBNull")
                        this.m_strPic = sqlDataReader[nameof(Pic)].ToString();
                    if (sqlDataReader[nameof(RareLevel)].GetType().Name != "DBNull")
                        this.m_iRareLevel = Convert.ToInt32(sqlDataReader[nameof(RareLevel)].ToString());
                    if (sqlDataReader[nameof(MP)].GetType().Name != "DBNull")
                        this.m_iMP = Convert.ToInt32(sqlDataReader[nameof(MP)].ToString());
                    if (sqlDataReader[nameof(StarLevel)].GetType().Name != "DBNull")
                        this.m_iStarLevel = Convert.ToInt32(sqlDataReader[nameof(StarLevel)].ToString());
                    if (sqlDataReader[nameof(GameAssetUrl)].GetType().Name != "DBNull")
                        this.m_strGameAssetUrl = sqlDataReader[nameof(GameAssetUrl)].ToString();
                    if (sqlDataReader[nameof(EvolutionID)].GetType().Name != "DBNull")
                        this.m_iEvolutionID = Convert.ToInt32(sqlDataReader[nameof(EvolutionID)].ToString());

                    if (sqlDataReader[nameof(HighAgility)].GetType().Name != "DBNull")
                        this.m_iHighAgility = Convert.ToInt32(sqlDataReader[nameof(HighAgility)].ToString());
                    if (sqlDataReader[nameof(HighAgilityGrow)].GetType().Name != "DBNull")
                        this.m_iHighAgilityGrow = Convert.ToInt32(sqlDataReader[nameof(HighAgilityGrow)].ToString());
                    if (sqlDataReader[nameof(HighAttack)].GetType().Name != "DBNull")
                        this.m_iHighAttack = Convert.ToInt32(sqlDataReader[nameof(HighAttack)].ToString());
                    if (sqlDataReader[nameof(HighAttackGrow)].GetType().Name != "DBNull")
                        this.m_iHighAttackGrow = Convert.ToInt32(sqlDataReader[nameof(HighAttackGrow)].ToString());
                    if (sqlDataReader[nameof(HighBlood)].GetType().Name != "DBNull")
                        this.m_iHighBlood = Convert.ToInt32(sqlDataReader[nameof(HighBlood)].ToString());
                    if (sqlDataReader[nameof(HighBloodGrow)].GetType().Name != "DBNull")
                        this.m_iHighBloodGrow = Convert.ToInt32(sqlDataReader[nameof(HighBloodGrow)].ToString());
                    if (sqlDataReader[nameof(HighDamage)].GetType().Name != "DBNull")
                        this.m_iHighDamage = Convert.ToInt32(sqlDataReader[nameof(HighDamage)].ToString());
                    if (sqlDataReader[nameof(HighDamageGrow)].GetType().Name != "DBNull")
                        this.m_iHighDamageGrow = Convert.ToInt32(sqlDataReader[nameof(HighDamageGrow)].ToString());
                    if (sqlDataReader[nameof(HighDefence)].GetType().Name != "DBNull")
                        this.m_iHighDefence = Convert.ToInt32(sqlDataReader[nameof(HighDefence)].ToString());
                    if (sqlDataReader[nameof(HighDefenceGrow)].GetType().Name != "DBNull")
                        this.m_iHighDefenceGrow = Convert.ToInt32(sqlDataReader[nameof(HighDefenceGrow)].ToString());
                    if (sqlDataReader[nameof(HighGuard)].GetType().Name != "DBNull")
                        this.m_iHighGuard = Convert.ToInt32(sqlDataReader[nameof(HighGuard)].ToString());
                    if (sqlDataReader[nameof(HighGuardGrow)].GetType().Name != "DBNull")
                        this.m_iHighGuardGrow = Convert.ToInt32(sqlDataReader[nameof(HighGuardGrow)].ToString());
                    if (sqlDataReader[nameof(HighLuck)].GetType().Name != "DBNull")
                        this.m_iHighLuck = Convert.ToInt32(sqlDataReader[nameof(HighLuck)].ToString());
                    if (sqlDataReader[nameof(HighLuckGrow)].GetType().Name != "DBNull")
                        this.m_iHighLuckGrow = Convert.ToInt32(sqlDataReader[nameof(HighLuckGrow)].ToString());

                    if (sqlDataReader[nameof(ID)].GetType().Name != "DBNull")
                        this.m_iID = Convert.ToInt32(sqlDataReader[nameof(ID)].ToString());
                    this.m_iOldID = this.m_iID;
                    this.m_iOldTemplateID = this.m_iTemplateID;
                    sqlDataReader.Close();
                    sqlCommand.Dispose();
                }
                else
                    this.m_bExistInDataBase = false;
            }
            catch (Exception ex)
            {
                this.m_strMessage = ex.Message;
            }
            finally
            {
                connection.Close();
            }
        }

        public Pet_Template_Info_Info(int _TemplateID)
        {
            string cmdText = "SELECT * FROM [Pet_Template_Info] WHERE 1=1 AND TemplateID=@TemplateID";
            SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
            connection.Open();
            try
            {
                SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object)_TemplateID;
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                if (sqlDataReader.HasRows)
                {
                    this.m_bExistInDataBase = true;
                    sqlDataReader.Read();
                    if (sqlDataReader[nameof(TemplateID)].GetType().Name != "DBNull")
                        this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof(TemplateID)].ToString());
                    if (sqlDataReader[nameof(Name)].GetType().Name != "DBNull")
                        this.m_strName = sqlDataReader[nameof(Name)].ToString();
                    if (sqlDataReader[nameof(KindID)].GetType().Name != "DBNull")
                        this.m_iKindID = Convert.ToInt32(sqlDataReader[nameof(KindID)].ToString());
                    if (sqlDataReader[nameof(Description)].GetType().Name != "DBNull")
                        this.m_strDescription = sqlDataReader[nameof(Description)].ToString();
                    if (sqlDataReader[nameof(Pic)].GetType().Name != "DBNull")
                        this.m_strPic = sqlDataReader[nameof(Pic)].ToString();
                    if (sqlDataReader[nameof(RareLevel)].GetType().Name != "DBNull")
                        this.m_iRareLevel = Convert.ToInt32(sqlDataReader[nameof(RareLevel)].ToString());
                    if (sqlDataReader[nameof(MP)].GetType().Name != "DBNull")
                        this.m_iMP = Convert.ToInt32(sqlDataReader[nameof(MP)].ToString());
                    if (sqlDataReader[nameof(StarLevel)].GetType().Name != "DBNull")
                        this.m_iStarLevel = Convert.ToInt32(sqlDataReader[nameof(StarLevel)].ToString());
                    if (sqlDataReader[nameof(GameAssetUrl)].GetType().Name != "DBNull")
                        this.m_strGameAssetUrl = sqlDataReader[nameof(GameAssetUrl)].ToString();
                    if (sqlDataReader[nameof(EvolutionID)].GetType().Name != "DBNull")
                        this.m_iEvolutionID = Convert.ToInt32(sqlDataReader[nameof(EvolutionID)].ToString());

                    if (sqlDataReader[nameof(HighAgility)].GetType().Name != "DBNull")
                        this.m_iHighAgility = Convert.ToInt32(sqlDataReader[nameof(HighAgility)].ToString());
                    if (sqlDataReader[nameof(HighAgilityGrow)].GetType().Name != "DBNull")
                        this.m_iHighAgilityGrow = Convert.ToInt32(sqlDataReader[nameof(HighAgilityGrow)].ToString());
                    if (sqlDataReader[nameof(HighAttack)].GetType().Name != "DBNull")
                        this.m_iHighAttack = Convert.ToInt32(sqlDataReader[nameof(HighAttack)].ToString());
                    if (sqlDataReader[nameof(HighAttackGrow)].GetType().Name != "DBNull")
                        this.m_iHighAttackGrow = Convert.ToInt32(sqlDataReader[nameof(HighAttackGrow)].ToString());
                    if (sqlDataReader[nameof(HighBlood)].GetType().Name != "DBNull")
                        this.m_iHighBlood = Convert.ToInt32(sqlDataReader[nameof(HighBlood)].ToString());
                    if (sqlDataReader[nameof(HighBloodGrow)].GetType().Name != "DBNull")
                        this.m_iHighBloodGrow = Convert.ToInt32(sqlDataReader[nameof(HighBloodGrow)].ToString());
                    if (sqlDataReader[nameof(HighDamage)].GetType().Name != "DBNull")
                        this.m_iHighDamage = Convert.ToInt32(sqlDataReader[nameof(HighDamage)].ToString());
                    if (sqlDataReader[nameof(HighDamageGrow)].GetType().Name != "DBNull")
                        this.m_iHighDamageGrow = Convert.ToInt32(sqlDataReader[nameof(HighDamageGrow)].ToString());
                    if (sqlDataReader[nameof(HighDefence)].GetType().Name != "DBNull")
                        this.m_iHighDefence = Convert.ToInt32(sqlDataReader[nameof(HighDefence)].ToString());
                    if (sqlDataReader[nameof(HighDefenceGrow)].GetType().Name != "DBNull")
                        this.m_iHighDefenceGrow = Convert.ToInt32(sqlDataReader[nameof(HighDefenceGrow)].ToString());
                    if (sqlDataReader[nameof(HighGuard)].GetType().Name != "DBNull")
                        this.m_iHighGuard = Convert.ToInt32(sqlDataReader[nameof(HighGuard)].ToString());
                    if (sqlDataReader[nameof(HighGuardGrow)].GetType().Name != "DBNull")
                        this.m_iHighGuardGrow = Convert.ToInt32(sqlDataReader[nameof(HighGuardGrow)].ToString());
                    if (sqlDataReader[nameof(HighLuck)].GetType().Name != "DBNull")
                        this.m_iHighLuck = Convert.ToInt32(sqlDataReader[nameof(HighLuck)].ToString());
                    if (sqlDataReader[nameof(HighLuckGrow)].GetType().Name != "DBNull")
                        this.m_iHighLuckGrow = Convert.ToInt32(sqlDataReader[nameof(HighLuckGrow)].ToString());

                    if (sqlDataReader[nameof(ID)].GetType().Name != "DBNull")
                        this.m_iID = Convert.ToInt32(sqlDataReader[nameof(ID)].ToString());
                    this.m_iOldID = this.m_iID;
                    this.m_iOldTemplateID = this.m_iTemplateID;
                    sqlDataReader.Close();
                    sqlCommand.Dispose();
                }
                else
                    this.m_bExistInDataBase = false;
            }
            catch (Exception ex)
            {
                this.m_strMessage = ex.Message;
            }
            finally
            {
                connection.Close();
            }
        }

        public bool Create()
        {
            string cmdText = "INSERT INTO [Pet_Template_Info] ([TemplateID],[Name],[KindID],[Description],[Pic],[RareLevel],[MP],[StarLevel],[GameAssetUrl],[EvolutionID],[HighAgility],[HighAgilityGrow],[HighAttack],[HighAttackGrow],[HighBlood],[HighBloodGrow],[HighDamage],[HighDamageGrow],[HighDefence],[HighDefenceGrow],[HighGuard],[HighGuardGrow],[HighLuck],[HighLuckGrow], OUTPUT [INSERTED].[ID] VALUES (@TemplateID, @Name, @KindID, @Description, @Pic, @RareLevel, @MP, @StarLevel, @GameAssetUrl, @EvolutionID,@HighAgility,@HighAgilityGrow,@HighAttack,@HighAttackGrow,@HighBlood,@HighBloodGrow,@HighDamage,@HighDamageGrow,@HighDefence,@HighDefenceGrow,@HighGuard,@HighGuardGrow,@HighLuck,@HighLuckGrow, );";
            SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
            connection.Open();
            try
            {
                SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object)this.m_iTemplateID;
                if (this.m_strName != null)
                    sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object)this.m_strName;
                else
                    sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@KindID", SqlDbType.Int).Value = (object)this.m_iKindID;
                if (this.m_strDescription != null)
                    sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object)this.m_strDescription;
                else
                    sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                if (this.m_strPic != null)
                    sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object)this.m_strPic;
                else
                    sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@RareLevel", SqlDbType.Int).Value = (object)this.m_iRareLevel;
                sqlCommand.Parameters.Add("@MP", SqlDbType.Int).Value = (object)this.m_iMP;
                sqlCommand.Parameters.Add("@StarLevel", SqlDbType.Int).Value = (object)this.m_iStarLevel;
                if (this.m_strGameAssetUrl != null)
                    sqlCommand.Parameters.Add("@GameAssetUrl", SqlDbType.NVarChar).Value = (object)this.m_strGameAssetUrl;
                else
                    sqlCommand.Parameters.Add("@GameAssetUrl", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@EvolutionID", SqlDbType.Int).Value = (object)this.m_iEvolutionID;

                sqlCommand.Parameters.Add("@HighAgility", SqlDbType.Int).Value = (object)this.m_iHighAgility;
                sqlCommand.Parameters.Add("@HighAgilityGrow", SqlDbType.Int).Value = (object)this.m_iHighAgilityGrow;
                sqlCommand.Parameters.Add("@HighAttack", SqlDbType.Int).Value = (object)this.m_iHighAttack;
                sqlCommand.Parameters.Add("@HighAttackGrow", SqlDbType.Int).Value = (object)this.m_iHighAttackGrow;
                sqlCommand.Parameters.Add("@HighBlood", SqlDbType.Int).Value = (object)this.m_iHighBlood;
                sqlCommand.Parameters.Add("@HighBloodGrow", SqlDbType.Int).Value = (object)this.m_iHighBloodGrow;
                sqlCommand.Parameters.Add("@HighDamageGrow", SqlDbType.Int).Value = (object)this.m_iHighDamageGrow;
                sqlCommand.Parameters.Add("@HighDefence", SqlDbType.Int).Value = (object)this.m_iHighDefence;
                sqlCommand.Parameters.Add("@HighDefenceGrow", SqlDbType.Int).Value = (object)this.m_iHighDefenceGrow;
                sqlCommand.Parameters.Add("@HighGuard", SqlDbType.Int).Value = (object)this.m_iHighGuard;
                sqlCommand.Parameters.Add("@HighGuardGrow", SqlDbType.Int).Value = (object)this.m_iHighGuardGrow;
                sqlCommand.Parameters.Add("@HighLuck", SqlDbType.Int).Value = (object)this.m_iHighLuck;
                sqlCommand.Parameters.Add("@HighLuckGrow", SqlDbType.Int).Value = (object)this.m_iHighLuckGrow;

                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object)this.m_iID;
                this.m_iID = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
                sqlCommand.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                this.m_strMessage = ex.Message;
                return false;
            }
            finally
            {
                connection.Close();
            }
        }

        public bool Update()
        {
            string cmdText = "UPDATE [Pet_Template_Info] SET [TemplateID] = @TemplateID, [Name] = @Name, [KindID] = @KindID, [Description] = @Description, [Pic] = @Pic, [RareLevel] = @RareLevel, [MP] = @MP, [StarLevel] = @StarLevel, [GameAssetUrl] = @GameAssetUrl, [EvolutionID] = @EvolutionID, [HighAgility] = @HighAgility,[HighAgilityGrow] = @HighAgilityGrow,[HighAttack] = @HighAttack,[HighAttackGrow] = @HighAttackGrow,[HighBlood] = @HighBlood,[HighBloodGrow] = @HighBloodGrow,[HighDamage] = @HighDamage,[HighDamageGrow] = @HighDamageGrow,[HighDefence] = @HighDefence,[HighDefenceGrow] = @HighDefenceGrow,[HighGuard] = @HighGuard,[HighGuardGrow] = @HighGuardGrow,[HighLuck] = @HighLuck,[HighLuckGrow] = @HighLuckGrow, [ID] = @ID WHERE ID = @OldID AND TemplateID = @OldTemplateID";
            SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
            connection.Open();
            bool flag;
            try
            {
                SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object)this.m_iTemplateID;
                if (this.m_strName != null)
                    sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object)this.m_strName;
                else
                    sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@KindID", SqlDbType.Int).Value = (object)this.m_iKindID;
                if (this.m_strDescription != null)
                    sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object)this.m_strDescription;
                else
                    sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                if (this.m_strPic != null)
                    sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object)this.m_strPic;
                else
                    sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@RareLevel", SqlDbType.Int).Value = (object)this.m_iRareLevel;
                sqlCommand.Parameters.Add("@MP", SqlDbType.Int).Value = (object)this.m_iMP;
                sqlCommand.Parameters.Add("@StarLevel", SqlDbType.Int).Value = (object)this.m_iStarLevel;
                if (this.m_strGameAssetUrl != null)
                    sqlCommand.Parameters.Add("@GameAssetUrl", SqlDbType.NVarChar).Value = (object)this.m_strGameAssetUrl;
                else
                    sqlCommand.Parameters.Add("@GameAssetUrl", SqlDbType.NVarChar).Value = (object)DBNull.Value;
                sqlCommand.Parameters.Add("@EvolutionID", SqlDbType.Int).Value = (object)this.m_iEvolutionID;

                sqlCommand.Parameters.Add("@HighAgility", SqlDbType.Int).Value = (object)this.m_iHighAgility;
                sqlCommand.Parameters.Add("@HighAgilityGrow", SqlDbType.Int).Value = (object)this.m_iHighAgilityGrow;
                sqlCommand.Parameters.Add("@HighAttack", SqlDbType.Int).Value = (object)this.m_iHighAttack;
                sqlCommand.Parameters.Add("@HighAttackGrow", SqlDbType.Int).Value = (object)this.m_iHighAttackGrow;
                sqlCommand.Parameters.Add("@HighBlood", SqlDbType.Int).Value = (object)this.m_iHighBlood;
                sqlCommand.Parameters.Add("@HighBloodGrow", SqlDbType.Int).Value = (object)this.m_iHighBloodGrow;
                sqlCommand.Parameters.Add("@HighDamageGrow", SqlDbType.Int).Value = (object)this.m_iHighDamageGrow;
                sqlCommand.Parameters.Add("@HighDefence", SqlDbType.Int).Value = (object)this.m_iHighDefence;
                sqlCommand.Parameters.Add("@HighDefenceGrow", SqlDbType.Int).Value = (object)this.m_iHighDefenceGrow;
                sqlCommand.Parameters.Add("@HighGuard", SqlDbType.Int).Value = (object)this.m_iHighGuard;
                sqlCommand.Parameters.Add("@HighGuardGrow", SqlDbType.Int).Value = (object)this.m_iHighGuardGrow;
                sqlCommand.Parameters.Add("@HighLuck", SqlDbType.Int).Value = (object)this.m_iHighLuck;
                sqlCommand.Parameters.Add("@HighLuckGrow", SqlDbType.Int).Value = (object)this.m_iHighLuckGrow;

                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object)this.m_iID;
                sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object)this.m_iOldID;
                sqlCommand.Parameters.Add("@OldTemplateID", SqlDbType.Int).Value = (object)this.m_iOldTemplateID;
                int num = sqlCommand.ExecuteNonQuery();
                sqlCommand.Dispose();
                if (num == 1)
                {
                    flag = true;
                    goto label_18;
                }
            }
            catch (Exception ex)
            {
                this.m_strMessage = ex.Message;
                flag = false;
                goto label_18;
            }
            finally
            {
                connection.Close();
            }
            flag = false;
        label_18:
            return flag;
        }

        public bool Delete()
        {
            string cmdText = "DELETE FROM [Pet_Template_Info] WHERE 1=1  AND [ID] = @ID AND [TemplateID] = @TemplateID";
            SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
            connection.Open();
            bool flag;
            try
            {
                SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object)this.m_iID;
                sqlCommand.Parameters.Add("@TemplateID", SqlDbType.NVarChar).Value = (object)this.m_iTemplateID;
                int num = sqlCommand.ExecuteNonQuery();
                sqlCommand.Dispose();
                if (num == 1)
                {
                    flag = true;
                    goto label_6;
                }
            }
            catch (Exception ex)
            {
                this.m_strMessage = ex.Message;
                flag = false;
                goto label_6;
            }
            finally
            {
                connection.Close();
            }
            flag = false;
        label_6:
            return flag;
        }

        public bool Save() => !this.m_bExistInDataBase ? this.Create() : this.Update();

        public string InsertQuery
        {
            get
            {
                string[] strArray1 = new string[49];
                strArray1[0] = "INSERT INTO [Pet_Template_Info] ([TemplateID],[Name],[KindID],[Description],[Pic],[RareLevel],[MP],[StarLevel],[GameAssetUrl],[EvolutionID],[HighAgility],[HighAgilityGrow],[HighAttack],[HighAttackGrow],[HighBlood],[HighBloodGrow],[HighDamage],[HighDamageGrow],[HighDefence],[HighDefenceGrow],[HighGuard],[HighGuardGrow],[HighLuck],[HighLuckGrow]) VALUES (";
                string[] strArray2 = strArray1;
                int templateId = this.TemplateID;
                string str1 = "'" + (object)this.TemplateID + "'";
                strArray2[1] = str1;
                strArray1[2] = ", ";
                strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
                strArray1[4] = ", ";
                string[] strArray3 = strArray1;
                int kindId = this.KindID;
                string str2 = "'" + (object)this.KindID + "'";
                strArray3[5] = str2;
                strArray1[6] = ", ";
                strArray1[7] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
                strArray1[8] = ", ";
                strArray1[9] = this.Pic == null ? "NULL" : "N'" + this.Pic + "'";
                strArray1[10] = ", ";

                string[] strArray4 = strArray1;
                int rareLevel = this.RareLevel;
                string str3 = "'" + (object)this.RareLevel + "'";
                strArray4[11] = str3;
                strArray1[12] = ", ";

                string[] strArray5 = strArray1;
                int mp = this.MP;
                string str4 = "'" + (object)this.MP + "'";
                strArray5[13] = str4;
                strArray1[14] = ", ";

                string[] strArray6 = strArray1;
                int starLevel = this.StarLevel;
                string str5 = "'" + (object)this.StarLevel + "'";
                strArray6[15] = str5;
                strArray1[16] = ", ";
                strArray1[17] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                strArray1[18] = ", ";

                string[] strArray7 = strArray1;
                int evolutionId = this.EvolutionID;
                string str6 = "'" + (object)this.EvolutionID + "'";
                strArray7[19] = str6;
                strArray1[20] = ", ";
                //strArray1[21] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[22] = ", ";

                string[] strArray8 = strArray1;
                string str7 = "'" + (object)this.HighAgility + "'";
                strArray8[21] = str7;
                strArray1[22] = ", ";
                //strArray1[25] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[26] = ", ";

                string[] strArray9 = strArray1;
                string str8 = "'" + (object)this.HighAgilityGrow + "'";
                strArray9[23] = str8;
                strArray1[24] = ", ";
                //strArray1[29] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[30] = ", ";

                string[] strArray10 = strArray1;
                string str9 = "'" + (object)this.HighAttack + "'";
                strArray10[25] = str9;
                strArray1[26] = ", ";
                //strArray1[33] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[34] = ", ";

                string[] strArray11 = strArray1;
                string str10 = "'" + (object)this.HighAttackGrow + "'";
                strArray11[27] = str10;
                strArray1[28] = ", ";
                //strArray1[37] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[38] = ", ";

                string[] strArray12 = strArray1;
                string str11 = "'" + (object)this.HighBlood + "'";
                strArray12[29] = str11;
                strArray1[30] = ", ";
                //strArray1[41] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[42] = ", ";

                string[] strArray13 = strArray1;
                string str12 = "'" + (object)this.HighBloodGrow + "'";
                strArray13[31] = str12;
                strArray1[32] = ", ";
                //strArray1[45] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[46] = ", ";

                string[] strArray14 = strArray1;
                string str13 = "'" + (object)this.HighDamage + "'";
                strArray14[33] = str13;
                strArray1[34] = ", ";
                //strArray1[49] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[50] = ", ";

                string[] strArray15 = strArray1;
                string str14 = "'" + (object)this.HighDamageGrow + "'";
                strArray15[35] = str14;
                strArray1[36] = ", ";
                //strArray1[53] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[54] = ", ";

                string[] strArray16 = strArray1;
                string str15 = "'" + (object)this.HighDefence + "'";
                strArray16[37] = str15;
                strArray1[38] = ", ";
                //strArray1[57] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[58] = ", ";

                string[] strArray17 = strArray1;
                string str16 = "'" + (object)this.HighDefenceGrow + "'";
                strArray17[39] = str16;
                strArray1[40] = ", ";
                //strArray1[61] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[62] = ", ";

                string[] strArray18 = strArray1;
                string str17 = "'" + (object)this.HighGuard + "'";
                strArray18[41] = str17;
                strArray1[42] = ", ";
                //strArray1[65] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[66] = ", ";

                string[] strArray19 = strArray1;
                string str18 = "'" + (object)this.HighGuardGrow + "'";
                strArray19[43] = str18;
                strArray1[44] = ", ";
                //strArray1[69] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[70] = ", ";

                string[] strArray20 = strArray1;
                string str19 = "'" + (object)this.HighLuck + "'";
                strArray20[45] = str19;
                strArray1[46] = ", ";
                //strArray1[73] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[74] = ", ";

                string[] strArray21 = strArray1;
                string str20 = "'" + (object)this.HighLuckGrow + "'";
                strArray21[47] = str20;
                //strArray1[68] = ", ";
                //strArray1[69] = this.GameAssetUrl == null ? "NULL" : "N'" + this.GameAssetUrl + "'";
                //strArray1[70] = ", ";

                strArray1[48] = ");";
                return string.Concat(strArray1);
            }
        }

        public string UpdateQuery
        {
            get
            {
                object[] objArray1 = new object[27];
                objArray1[0] = (object)"UPDATE [Pet_Template_Info] SET [TemplateID] = ";
                object[] objArray2 = objArray1;
                int templateId = this.TemplateID;
                string str1 = "'" + (object)this.TemplateID + "'";
                objArray2[1] = (object)str1;
                objArray1[2] = (object)", [Name] = ";
                objArray1[3] = this.Name == null ? (object)"NULL" : (object)("N'" + this.Name + "'");
                objArray1[4] = (object)", [KindID] = ";
                object[] objArray3 = objArray1;
                int kindId = this.KindID;
                string str2 = "'" + (object)this.KindID + "'";
                objArray3[5] = (object)str2;
                objArray1[6] = (object)", [Description] = ";
                objArray1[7] = this.Description == null ? (object)"NULL" : (object)("N'" + this.Description + "'");
                objArray1[8] = (object)", [Pic] = ";
                objArray1[9] = this.Pic == null ? (object)"NULL" : (object)("N'" + this.Pic + "'");
                objArray1[10] = (object)", [RareLevel] = ";
                object[] objArray4 = objArray1;
                int rareLevel = this.RareLevel;
                string str3 = "'" + (object)this.RareLevel + "'";
                objArray4[11] = (object)str3;
                objArray1[12] = (object)", [MP] = ";
                object[] objArray5 = objArray1;
                int mp = this.MP;
                string str4 = "'" + (object)this.MP + "'";
                objArray5[13] = (object)str4;
                objArray1[14] = (object)", [StarLevel] = ";
                object[] objArray6 = objArray1;
                int starLevel = this.StarLevel;
                string str5 = "'" + (object)this.StarLevel + "'";
                objArray6[15] = (object)str5;
                objArray1[16] = (object)", [GameAssetUrl] = ";
                objArray1[17] = this.GameAssetUrl == null ? (object)"NULL" : (object)("N'" + this.GameAssetUrl + "'");
                objArray1[18] = (object)", [EvolutionID] = ";
                object[] objArray7 = objArray1;
                int evolutionId = this.EvolutionID;
                string str6 = "'" + (object)this.EvolutionID + "'";
                objArray7[19] = (object)str6;
                objArray1[20] = (object)", [ID] = ";
                object[] objArray8 = objArray1;
                int id = this.ID;
                string str7 = "'" + (object)this.ID + "'";
                objArray8[21] = (object)str7;
                objArray1[22] = (object)" WHERE ID = '";
                objArray1[23] = (object)this.m_iOldID;
                objArray1[24] = (object)"' AND TemplateID = '";
                objArray1[25] = (object)this.m_iOldTemplateID;
                objArray1[26] = (object)"'";
                return string.Concat(objArray1);
            }
        }

        public string DeleteQuery
        {
            get
            {
                int id = this.ID;
                string str1 = "'" + (object)this.ID + "'";
                int templateId = this.TemplateID;
                string str2 = "'" + (object)this.TemplateID + "'";
                return "DELETE FROM [Pet_Template_Info] WHERE 1=1  AND [ID] = " + str1 + " AND [TemplateID] = " + str2;
            }
        }
    }
}
