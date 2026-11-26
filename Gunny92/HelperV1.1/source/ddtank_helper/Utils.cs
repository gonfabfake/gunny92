using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ddtank_helper;
using ddtankconnect;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

public static class Utils
{
	public static DataTable Haskey;

	public static DataTable ListPlace;

	public static DateTime NOW
	{
		get
		{
			string strQuery = "SELECT GETDATE()";
			ConnectDataBase connectDataBase = new ConnectDataBase("");
			DataTable dataTable = connectDataBase.Query(strQuery);
			if (dataTable.Rows.Count > 0)
			{
				return (DateTime)dataTable.Rows[0][0];
			}
			return DateTime.Now;
		}
	}

	public static byte[] ToByteArray(this Image img)
	{
		MemoryStream memoryStream = new MemoryStream();
		img.Save(memoryStream, ImageFormat.Gif);
		return memoryStream.ToArray();
	}

	public static Image ToImage(this byte[] bArray)
	{
		MemoryStream stream = new MemoryStream(bArray);
		return Image.FromStream(stream);
	}

	public static int ToInt(this object obj)
	{
		try
		{
			return int.Parse(obj.ToString());
		}
		catch
		{
			return 0;
		}
	}

	public static DateTime ToDate(this object obj)
	{
		try
		{
			return DateTime.Parse(obj.ToString());
		}
		catch
		{
			MessageBox.Show("O valor informado não é um número; o sistema usará 0 como padrão. Verifique novamente!");
			return DateTime.Now;
		}
	}

	public static double ToDouble(this object obj)
	{
		return double.Parse(obj.ToString());
	}

	public static string MD5(this string Message, Encoding e)
	{
		MD5 mD = System.Security.Cryptography.MD5.Create();
		byte[] array = mD.ComputeHash(e.GetBytes(Message));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString().ToUpper();
	}

	public static void ClearBindings(this LayoutControlGroup loc)
	{
		foreach (LayoutControlItem item in loc.Items)
		{
			if (item.Control != null)
			{
				item.Control.DataBindings.Clear();
			}
		}
	}

	public static void ClearDatas(this LayoutControlGroup loc)
	{
		foreach (LayoutControlItem item in loc.Items)
		{
			if (!(item.TypeName != "EmptySpaceItem") || !(item.TypeName != "SimpleButton"))
			{
				continue;
			}
			try
			{
				if (item.Visibility == LayoutVisibility.Never || item.Control.Name.EndsWith("_"))
				{
					continue;
				}
				string name = item.Control.Name;
				switch (name.Substring(0, 3))
				{
					case "ptb":
						if (item.Control.GetType().Name == "PictureBox")
						{
							((PictureBox)item.Control).Image = null;
						}
						if (item.Control.GetType().Name == "PictureEdit")
						{
							((PictureEdit)item.Control).Image = null;
						}
						break;
					case "dte":
						if (item.Control.GetType().Name == "DateEdit")
						{
							((DateEdit)item.Control).DateTime = default(DateTime);
						}
						if (item.Control.GetType().Name == "DateTimePicker")
						{
							((DateTimePicker)item.Control).Value = default(DateTime);
						}
						break;
					case "lue":
						((LookUpEdit)item.Control).EditValue = null;
						break;
					case "cke":
						((CheckEdit)item.Control).Checked = false;
						break;
					case "cmb":
						item.Control.Text = "";
						break;
					case "txt":
						item.Control.Text = "";
						break;
				}
			}
			catch
			{
			}
		}
	}

	public static void LoadInfoNB<T>(this LayoutControlGroup loc, T info)
	{
		foreach (LayoutControlItem item in loc.Items)
		{
			if (!(item.TypeName != "EmptySpaceItem") || !(item.TypeName != "SimpleButton"))
			{
				continue;
			}
			try
			{
				if (item.Visibility == LayoutVisibility.Never || item.Control.Name.EndsWith("_"))
				{
					continue;
				}
				string name = item.Control.Name;
				PropertyInfo[] properties = info.GetType().GetProperties();
				switch (name.Substring(0, 3))
				{
					case "dte":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									if (item.Control.GetType().Name == "DateEdit")
									{
										((DateEdit)item.Control).DateTime = (DateTime)properties[i].GetValue(info, null);
									}
									if (item.Control.GetType().Name == "DateTimePicker")
									{
										((DateTimePicker)item.Control).Value = (DateTime)properties[i].GetValue(info, null);
									}
								}
							}
							break;
						}
					case "lue":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									((LookUpEdit)item.Control).EditValue = (bool)properties[i].GetValue(info, null);
								}
							}
							break;
						}
					case "cke":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									((CheckEdit)item.Control).Checked = (bool)properties[i].GetValue(info, null);
								}
							}
							break;
						}
					case "cmb":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.Text = properties[i].GetValue(info, null).ToString();
								}
							}
							break;
						}
					case "txt":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.Text = properties[i].GetValue(info, null).ToString();
								}
							}
							break;
						}
				}
			}
			catch
			{
			}
		}
	}

	public static void LoadInfo<T>(this LayoutControlGroup loc, T info)
	{
		foreach (LayoutControlItem item in loc.Items)
		{
			try
			{
				if (item.Control != null)
				{
					item.Control.DataBindings.Clear();
				}
			}
			catch
			{
			}
			if (!(item.TypeName != "EmptySpaceItem") || !(item.TypeName != "SimpleButton"))
			{
				continue;
			}
			try
			{
				if (item.Visibility == LayoutVisibility.Never || item.Control.Name.EndsWith("_"))
				{
					continue;
				}
				string name = item.Control.Name;
				PropertyInfo[] properties = info.GetType().GetProperties();
				switch (name.Substring(0, 3))
				{
					case "txt":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Text", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "rdg":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("EditValue", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "cmb":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Text", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "cke":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Checked", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "lue":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("EditValue", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "dte":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									if (item.Control.GetType().Name == "DateEdit")
									{
										item.Control.DataBindings.Add(new Binding("DateTime", info, properties[i].Name, formattingEnabled: true));
									}
									if (item.Control.GetType().Name == "DateTimePicker")
									{
										item.Control.DataBindings.Add(new Binding("Value", info, properties[i].Name, formattingEnabled: true));
									}
									if (item.Control.GetType().Name == "TimeEdit")
									{
										item.Control.DataBindings.Add(new Binding("Time", info, properties[i].Name, formattingEnabled: true));
									}
								}
							}
							break;
						}
					case "ptb":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Image", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "cal":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Value", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
					case "lbc":
						{
							for (int i = 0; i < properties.Length; i++)
							{
								if (name.Substring(3) == properties[i].Name)
								{
									item.Control.DataBindings.Add(new Binding("Text", info, properties[i].Name, formattingEnabled: true));
								}
							}
							break;
						}
				}
			}
			catch
			{
			}
		}
	}

	public static void LoadInfo(this LayoutControlGroup loc, DataTable dt)
	{
		foreach (LayoutControlItem item in loc.Items)
		{
			if (item.Control != null)
			{
				item.Control.DataBindings.Clear();
			}
			if (!(item.TypeName != "EmptySpaceItem") || !(item.TypeName != "SimpleButton"))
			{
				continue;
			}
			try
			{
				if (item.Visibility == LayoutVisibility.Never || item.Control.Name.EndsWith("_"))
				{
					continue;
				}
				string name = item.Control.Name;
				switch (name.Substring(0, 3))
				{
					case "txt":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("Text", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
					case "cmb":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("Text", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
					case "cke":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("Checked", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
					case "lue":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("EditValue", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
					case "dte":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									if (item.Control.GetType().Name == "DateEdit")
									{
										item.Control.DataBindings.Add(new Binding("DateTime", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
									}
									if (item.Control.GetType().Name == "DateTimePicker")
									{
										item.Control.DataBindings.Add(new Binding("Value", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
									}
								}
							}
							break;
						}
					case "ptb":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("Image", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
					case "lbc":
						{
							for (int i = 0; i < dt.Columns.Count; i++)
							{
								if (name.Substring(3) == dt.Columns[i].ColumnName)
								{
									item.Control.DataBindings.Add(new Binding("Text", dt, dt.Columns[i].ColumnName, formattingEnabled: true));
								}
							}
							break;
						}
				}
			}
			catch
			{
			}
		}
	}

	public static LookUpEdit GetData(this LookUpEdit lue, DataTable table, string valueMember = "", string displayMember = "", bool showHeader = false, bool showFooter = false, bool noChoose = false, bool chooseAll = false, string nullText = "----Selecionar----")
	{
		lue.Properties.Columns.Clear();
		int num = 0;
		int num2 = 0;
		object obj = new object();
		object obj2 = new object();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Key"))
			{
				if (table.Columns[i].DataType.Name.Contains("Int"))
				{
					obj = 0;
					obj2 = -1;
				}
				if (table.Columns[i].DataType.Name == "String")
				{
					obj = "0";
					obj2 = "-1";
				}
				num = i;
				break;
			}
		}
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Name"))
			{
				num2 = i;
				break;
			}
		}
		if (chooseAll)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = " ----Selecionar tudo---- ";
			array[num] = obj;
			table.Rows.Add(array);
		}
		if (noChoose)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = ((nullText == "") ? " ----Não selecionar---- " : nullText);
			array[num] = obj2;
			table.Rows.Add(array);
		}
		if (nullText != "")
		{
			lue.Properties.NullText = nullText;
		}
		DataView defaultView = table.DefaultView;
		defaultView.Sort = table.Columns[num2].ColumnName + " ASC";
		table = defaultView.Table;
		lue.Properties.DataSource = table;
		lue.Properties.ShowFooter = showFooter;
		lue.Properties.ShowHeader = showHeader;
		valueMember = ((valueMember == "") ? table.Columns[num].ColumnName : valueMember);
		lue.Properties.ValueMember = valueMember;
		lue.Properties.DisplayMember = ((displayMember == "") ? table.Columns[num2].ColumnName : displayMember);
		lue.Properties.Columns.Add(new LookUpColumnInfo((displayMember == "") ? table.Columns[num2].ColumnName : displayMember, "Nome"));
		lue.Properties.SearchMode = SearchMode.AutoComplete;
		lue.Properties.TextEditStyle = TextEditStyles.Standard;
		lue.KeyDown += delegate (object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				lue.EditValue = null;
			}
		};
		return lue;
	}

	public static GridLookUpEdit GetData(this GridLookUpEdit lue, DataTable table, string valueMember = "", string displayMember = "", bool showHeader = false, bool showFooter = false, bool noChoose = false, bool chooseAll = false, string nullText = "----Selecionar----")
	{
		int num = 0;
		int num2 = 0;
		object obj = new object();
		object obj2 = new object();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Key"))
			{
				if (table.Columns[i].DataType.Name.Contains("Int"))
				{
					obj = 0;
					obj2 = -1;
				}
				if (table.Columns[i].DataType.Name == "String")
				{
					obj = "0";
					obj2 = "-1";
				}
				num = i;
				break;
			}
		}
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Name"))
			{
				num2 = i;
				break;
			}
		}
		if (chooseAll)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = "----Selecionar Tudo----";
			array[num] = obj;
			table.Rows.Add(array);
		}
		if (noChoose)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = ((nullText == "") ? "----Não selecionar----" : nullText);
			array[num] = obj2;
			table.Rows.Add(array);
		}
		if (nullText != "")
		{
			lue.Properties.NullText = nullText;
		}
		DataView defaultView = table.DefaultView;
		defaultView.Sort = table.Columns[num2].ColumnName + " ASC";
		table = defaultView.Table;
		lue.Properties.DataSource = table;
		lue.Properties.ShowFooter = showFooter;
		valueMember = ((valueMember == "") ? table.Columns[num].ColumnName : valueMember);
		lue.Properties.ValueMember = valueMember;
		lue.Properties.DisplayMember = ((displayMember == "") ? table.Columns[num2].ColumnName : displayMember);
		lue.Properties.TextEditStyle = TextEditStyles.Standard;
		lue.KeyDown += delegate (object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				lue.EditValue = null;
			}
		};
		return lue;
	}

	public static RepositoryItemLookUpEdit GetData(this RepositoryItemLookUpEdit lue, DataTable table, string valueMember = "", string displayMember = "", bool showHeader = false, bool showFooter = false, bool noChoose = false, bool chooseAll = false, string nullText = "----Selecionar----")
	{
		lue.Columns.Clear();
		int num = 0;
		int num2 = 0;
		object obj = new object();
		object obj2 = new object();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Key"))
			{
				if (table.Columns[i].DataType.Name.Contains("Int"))
				{
					obj = 0;
					obj2 = -1;
				}
				if (table.Columns[i].DataType.Name == "String")
				{
					obj = "0";
					obj2 = "-1";
				}
				num = i;
				break;
			}
		}
		for (int i = 0; i < table.Columns.Count; i++)
		{
			if (table.Columns[i].ColumnName.EndsWith("Name"))
			{
				num2 = i;
				break;
			}
		}
		if (chooseAll)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = "----Selecionar Tudo----";
			array[num] = obj;
			table.Rows.Add(array);
		}
		if (noChoose)
		{
			object[] array = new object[table.Columns.Count];
			array[num2] = ((nullText == "") ? "----Não selecionar----" : nullText);
			array[num] = obj2;
			table.Rows.Add(array);
		}
		if (nullText != "")
		{
			lue.NullText = nullText;
		}
		DataView defaultView = table.DefaultView;
		defaultView.Sort = table.Columns[num2].ColumnName + " ASC";
		table = defaultView.Table;
		lue.DataSource = table;
		lue.ShowFooter = showFooter;
		lue.ShowHeader = showHeader;
		lue.DisplayMember = ((displayMember == "") ? table.Columns[num2].ColumnName : displayMember);
		lue.ValueMember = ((valueMember == "") ? table.Columns[num].ColumnName : valueMember);
		lue.Columns.Add(new LookUpColumnInfo((displayMember == "") ? table.Columns[num2].ColumnName : displayMember, "Nome"));
		lue.SearchMode = SearchMode.AutoComplete;
		lue.TextEditStyle = TextEditStyles.Standard;
		lue.KeyDown += delegate (object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
			}
		};
		return lue;
	}

	public static string MD5(this string Message)
	{
		MD5 mD = System.Security.Cryptography.MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.Unicode.GetBytes(Message));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static DateTime ToNewDate(this DateTime dteTime)
	{
		dteTime = dteTime.AddSeconds(-dteTime.Second);
		dteTime = dteTime.AddMinutes(-dteTime.Minute);
		dteTime = dteTime.AddMilliseconds(-dteTime.Millisecond);
		dteTime = dteTime.AddHours(-dteTime.Hour);
		return dteTime;
	}

	public static DateTime ToEndDate(this DateTime dteTime)
	{
		dteTime = dteTime.AddSeconds(59 - dteTime.Second);
		dteTime = dteTime.AddMinutes(59 - dteTime.Minute);
		dteTime = dteTime.AddMilliseconds(99 - dteTime.Millisecond);
		dteTime = dteTime.AddHours(23 - dteTime.Hour);
		return dteTime;
	}

	public static string Encrypt(string toEncrypt, string key = "Conket", bool useHashing = true)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
		byte[] key2;
		if (useHashing)
		{
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			key2 = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(key));
		}
		else
		{
			key2 = Encoding.UTF8.GetBytes(key);
		}
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
		tripleDESCryptoServiceProvider.Key = key2;
		tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
		tripleDESCryptoServiceProvider.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider2 = tripleDESCryptoServiceProvider;
		ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider2.CreateEncryptor();
		byte[] array = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	public static string Decrypt(string toDecrypt, string key = "Conket", bool useHashing = true)
	{
		if (string.IsNullOrEmpty(toDecrypt))
		{
			return toDecrypt;
		}
		byte[] array = Convert.FromBase64String(toDecrypt);
		byte[] key2;
		if (useHashing)
		{
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			key2 = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(key));
		}
		else
		{
			key2 = Encoding.UTF8.GetBytes(key);
		}
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
		tripleDESCryptoServiceProvider.Key = key2;
		tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
		tripleDESCryptoServiceProvider.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider2 = tripleDESCryptoServiceProvider;
		ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider2.CreateDecryptor();
		byte[] bytes = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		return Encoding.UTF8.GetString(bytes);
	}

	public static void InitUtils()
	{
		ListPlace = new DataTable();
		ListPlace.Columns.Add("ID", typeof(int));
		ListPlace.Columns.Add("Name", typeof(string));
		ListPlace.Rows.Add(0, "Chapéu");
		ListPlace.Rows.Add(1, "Olhos");
		ListPlace.Rows.Add(2, "Cabelo");
		ListPlace.Rows.Add(3, "Decoração");
		ListPlace.Rows.Add(4, "Áo");
		ListPlace.Rows.Add(5, "Olhos");
		ListPlace.Rows.Add(6, "Arma Principal");
		ListPlace.Rows.Add(7, "Pulseira");
		ListPlace.Rows.Add(8, "Pulseira");
		ListPlace.Rows.Add(9, "Anel");
		ListPlace.Rows.Add(10, "Anel");
		ListPlace.Rows.Add(11, "Conjunto");
		ListPlace.Rows.Add(12, "Colar");
		ListPlace.Rows.Add(13, "Asas");
		ListPlace.Rows.Add(14, "Balão de Chat");
		ListPlace.Rows.Add(15, "Arma Secundária");
		ListPlace.Rows.Add(16, "Anel");
		Haskey = new DataTable();
		Haskey.Columns.Add("ID", typeof(int));
		Haskey.Columns.Add("Name", typeof(string));
		if (Form1.Lang == "eng")
		{
			Haskey.Rows.Add(1, "Enter code to receive gift");
			Haskey.Rows.Add(3, "Login game to receive gift");
		}
		else
		{
			Haskey.Rows.Add(1, "Inserir código para receber presente");
			Haskey.Rows.Add(3, "Entrar no jogo para receber o presente");
		}
	}

	public static string Explode(this string strValue, string strStart, string strEnd)
	{
		try
		{
			string text = strValue.Substring(strValue.IndexOf(strStart) + strStart.Length);
			return text.Substring(0, text.IndexOf(strEnd));
		}
		catch
		{
			return "";
		}
	}
}
