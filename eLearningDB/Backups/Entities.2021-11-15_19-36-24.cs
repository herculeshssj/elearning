using System;
using System.Collections;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NsseLearningDB {

	public class ENPessoaAtributoEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "942b5aba-00c2-48ea-9757-3e532717410f", "PessoaAtributo", "`elearning`.`pessoa_atributo`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`pessoa_atributo`"; 
					}
				} catch {
					return "`elearning`.`pessoa_atributo`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENPessoaAtributoEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "atributoid", "AtributoId"
			}
			, { "pessoaid", "PessoaId"
			}
			, { "valoratributo", "ValorAtributo"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENPessoaAtributoEntityConfiguration.GetPhysicalTableName();
		}
	} // ENPessoaAtributoEntity

	/// <summary>
	/// Entity <code>ENPessoaAtributoEntityRecord</code> that represents the Service Studio entity
	///  <code>PessoaAtributo</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("PessoaAtributo", "ulorlMIA6kiXVz5TJxdBDw", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`pessoa_atributo`", null)]
	[Serializable()]
	public partial struct ENPessoaAtributoEntityRecord: ISerializable, ITypedRecord<ENPessoaAtributoEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*xWxf_xbRWUWJVK3azeazpQ");
		internal static readonly GlobalObjectKey IdAtributoId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Ob0RWeEJskisIRp2K8FlcA");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*U0iRGNRaUU+n9ODZvxmlMQ");
		internal static readonly GlobalObjectKey IdValorAtributo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*dk+qwqXEdE+6W_whWHj9kg");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("AtributoId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("AtributoId")]
		private long _ssAtributoId;
		public long ssAtributoId {
			get {
				return _ssAtributoId;
			}
			set {
				if ((_ssAtributoId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssAtributoId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssPessoaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ValorAtributo", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("ValorAtributo")]
		private string _ssValorAtributo;
		public string ssValorAtributo {
			get {
				return _ssValorAtributo;
			}
			set {
				if ((_ssValorAtributo!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssValorAtributo = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENPessoaAtributoEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssPessoaId = 0L;
			_ssValorAtributo = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "PessoaAtributo.Id", 0L);
			ssAtributoId = r.ReadEntityReferenceLongInteger(index++, "PessoaAtributo.AtributoId", 0L);
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "PessoaAtributo.PessoaId", 0L);
			ssValorAtributo = r.ReadText(index++, "PessoaAtributo.ValorAtributo", "");
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENPessoaAtributoEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENPessoaAtributoEntityRecord a, ENPessoaAtributoEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssAtributoId != b.ssAtributoId) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			if (a.ssValorAtributo != b.ssValorAtributo) return false;
			return true;
		}

		public static bool operator != (ENPessoaAtributoEntityRecord a, ENPessoaAtributoEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENPessoaAtributoEntityRecord)) return false;
			return (this == (ENPessoaAtributoEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssAtributoId.GetHashCode()
				^ ssPessoaId.GetHashCode()
				^ ssValorAtributo.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENPessoaAtributoEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssPessoaId = 0L;
			_ssValorAtributo = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAtributoId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAtributoId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAtributoId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssValorAtributo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssValorAtributo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssValorAtributo = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENPessoaAtributoEntityRecord Duplicate() {
			ENPessoaAtributoEntityRecord t;
			t._ssId = this._ssId;
			t._ssAtributoId = this._ssAtributoId;
			t._ssPessoaId = this._ssPessoaId;
			t._ssValorAtributo = this._ssValorAtributo;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".AtributoId")) VarValue.AppendAttribute(recordElem, "AtributoId", ssAtributoId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "AtributoId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ValorAtributo")) VarValue.AppendAttribute(recordElem, "ValorAtributo", ssValorAtributo, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "ValorAtributo");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "atributoid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".AtributoId")) variable.Value = ssAtributoId; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			} else if (head == "valoratributo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ValorAtributo")) variable.Value = ssValorAtributo; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdValorAtributo)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdValorAtributo)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdAtributoId) {
				return ssAtributoId;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else if (key == IdValorAtributo) {
				return ssValorAtributo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssAtributoId = (long) other.AttributeGet(IdAtributoId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdAtributoId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdAtributoId);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdPessoaId);
			ssValorAtributo = (string) other.AttributeGet(IdValorAtributo);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdValorAtributo);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdValorAtributo);
		}
		public bool IsDefault() {
			ENPessoaAtributoEntityRecord defaultStruct = new ENPessoaAtributoEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssAtributoId != defaultStruct.ssAtributoId) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			if (this.ssValorAtributo != defaultStruct.ssValorAtributo) return false;
			return true;
		}
	} // ENPessoaAtributoEntityRecord

	public class ENDesafioAtributoEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "ab16f44d-02d4-4edc-ba40-9a8f939a653b", "DesafioAtributo", "`elearning`.`desafio_atributo`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`desafio_atributo`"; 
					}
				} catch {
					return "`elearning`.`desafio_atributo`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENDesafioAtributoEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "atributoid", "AtributoId"
			}
			, { "desafioid", "DesafioId"
			}
			, { "valoratributo", "ValorAtributo"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENDesafioAtributoEntityConfiguration.GetPhysicalTableName();
		}
	} // ENDesafioAtributoEntity

	/// <summary>
	/// Entity <code>ENDesafioAtributoEntityRecord</code> that represents the Service Studio entity
	///  <code>DesafioAtributo</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("DesafioAtributo", "TfQWq9QC3E66QJqPk5plOw", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`desafio_atributo`", null)]
	[Serializable()]
	public partial struct ENDesafioAtributoEntityRecord: ISerializable, ITypedRecord<ENDesafioAtributoEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*P0Mo8+jCjk6_PIGiN4_8Xg");
		internal static readonly GlobalObjectKey IdAtributoId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*G91ZFvUhvEa15MX9S7eFTA");
		internal static readonly GlobalObjectKey IdDesafioId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*ZKPo_ohlbU6D0F2kGAUVGQ");
		internal static readonly GlobalObjectKey IdValorAtributo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*qwmWHYEELUG4BXLWE1EIKw");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("AtributoId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("AtributoId")]
		private long _ssAtributoId;
		public long ssAtributoId {
			get {
				return _ssAtributoId;
			}
			set {
				if ((_ssAtributoId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssAtributoId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DesafioId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("DesafioId")]
		private long _ssDesafioId;
		public long ssDesafioId {
			get {
				return _ssDesafioId;
			}
			set {
				if ((_ssDesafioId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssDesafioId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ValorAtributo", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("ValorAtributo")]
		private string _ssValorAtributo;
		public string ssValorAtributo {
			get {
				return _ssValorAtributo;
			}
			set {
				if ((_ssValorAtributo!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssValorAtributo = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENDesafioAtributoEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssDesafioId = 0L;
			_ssValorAtributo = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "DesafioAtributo.Id", 0L);
			ssAtributoId = r.ReadEntityReferenceLongInteger(index++, "DesafioAtributo.AtributoId", 0L);
			ssDesafioId = r.ReadEntityReferenceLongInteger(index++, "DesafioAtributo.DesafioId", 0L);
			ssValorAtributo = r.ReadText(index++, "DesafioAtributo.ValorAtributo", "");
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENDesafioAtributoEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENDesafioAtributoEntityRecord a, ENDesafioAtributoEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssAtributoId != b.ssAtributoId) return false;
			if (a.ssDesafioId != b.ssDesafioId) return false;
			if (a.ssValorAtributo != b.ssValorAtributo) return false;
			return true;
		}

		public static bool operator != (ENDesafioAtributoEntityRecord a, ENDesafioAtributoEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENDesafioAtributoEntityRecord)) return false;
			return (this == (ENDesafioAtributoEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssAtributoId.GetHashCode()
				^ ssDesafioId.GetHashCode()
				^ ssValorAtributo.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENDesafioAtributoEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssDesafioId = 0L;
			_ssValorAtributo = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAtributoId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAtributoId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAtributoId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDesafioId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDesafioId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDesafioId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssValorAtributo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssValorAtributo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssValorAtributo = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENDesafioAtributoEntityRecord Duplicate() {
			ENDesafioAtributoEntityRecord t;
			t._ssId = this._ssId;
			t._ssAtributoId = this._ssAtributoId;
			t._ssDesafioId = this._ssDesafioId;
			t._ssValorAtributo = this._ssValorAtributo;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".AtributoId")) VarValue.AppendAttribute(recordElem, "AtributoId", ssAtributoId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "AtributoId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DesafioId")) VarValue.AppendAttribute(recordElem, "DesafioId", ssDesafioId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "DesafioId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ValorAtributo")) VarValue.AppendAttribute(recordElem, "ValorAtributo", ssValorAtributo, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "ValorAtributo");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "atributoid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".AtributoId")) variable.Value = ssAtributoId; else variable.Optimized = true;
			} else if (head == "desafioid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DesafioId")) variable.Value = ssDesafioId; else variable.Optimized = true;
			} else if (head == "valoratributo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ValorAtributo")) variable.Value = ssValorAtributo; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdDesafioId)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdValorAtributo)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdDesafioId)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdValorAtributo)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdAtributoId) {
				return ssAtributoId;
			} else if (key == IdDesafioId) {
				return ssDesafioId;
			} else if (key == IdValorAtributo) {
				return ssValorAtributo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssAtributoId = (long) other.AttributeGet(IdAtributoId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdAtributoId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdAtributoId);
			ssDesafioId = (long) other.AttributeGet(IdDesafioId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdDesafioId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdDesafioId);
			ssValorAtributo = (string) other.AttributeGet(IdValorAtributo);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdValorAtributo);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdValorAtributo);
		}
		public bool IsDefault() {
			ENDesafioAtributoEntityRecord defaultStruct = new ENDesafioAtributoEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssAtributoId != defaultStruct.ssAtributoId) return false;
			if (this.ssDesafioId != defaultStruct.ssDesafioId) return false;
			if (this.ssValorAtributo != defaultStruct.ssValorAtributo) return false;
			return true;
		}
	} // ENDesafioAtributoEntityRecord

	public class ENDesafioEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "23b97252-4b0f-47d2-9c7b-c4cabcadc9c0", "Desafio", "`elearning`.`desafio`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`desafio`"; 
					}
				} catch {
					return "`elearning`.`desafio`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENDesafioEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "pessoaid", "PessoaId"
			}
			, { "statusdesafio", "StatusDesafio"
			}
			, { "disciplinaid", "DisciplinaId"
			}
			, { "descricao", "Descricao"
			}
			, { "turmaid", "TurmaId"
			}
			, { "titulo", "Titulo"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENDesafioEntityConfiguration.GetPhysicalTableName();
		}
	} // ENDesafioEntity

	/// <summary>
	/// Entity <code>ENDesafioEntityRecord</code> that represents the Service Studio entity
	///  <code>Desafio</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Desafio", "UnK5Iw9L0kece8TKvK3JwA", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`desafio`", null)]
	[Serializable()]
	public partial struct ENDesafioEntityRecord: ISerializable, ITypedRecord<ENDesafioEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*AfuvDwA70EGV4qzSDa3Tqg");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*qm6ke_qZPUirbxIeS2kOAw");
		internal static readonly GlobalObjectKey IdStatusDesafio = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*4sZn2n63+kOG6McHDiYX8Q");
		internal static readonly GlobalObjectKey IdDisciplinaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*BiHqr_4u9kK31samMC_tAw");
		internal static readonly GlobalObjectKey IdDescricao = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*C0JM7dVi6UC1RSfxokBFvw");
		internal static readonly GlobalObjectKey IdTurmaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*SXTpRKn3nkS4mDLw7tYiCg");
		internal static readonly GlobalObjectKey IdTitulo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*4mdVNSOHMkyrB8Fw+keyOg");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(7, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssPessoaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("StatusDesafio", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("StatusDesafio")]
		private int _ssStatusDesafio;
		public int ssStatusDesafio {
			get {
				return _ssStatusDesafio;
			}
			set {
				if ((_ssStatusDesafio!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssStatusDesafio = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DisciplinaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("DisciplinaId")]
		private long _ssDisciplinaId;
		public long ssDisciplinaId {
			get {
				return _ssDisciplinaId;
			}
			set {
				if ((_ssDisciplinaId!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssDisciplinaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Descricao", 300, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Descricao")]
		private string _ssDescricao;
		public string ssDescricao {
			get {
				return _ssDescricao;
			}
			set {
				if ((_ssDescricao!=value) || OptimizedAttributes[4]) {
					ChangedAttributes[4] = true;
					_ssDescricao = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("TurmaId", 0, false, false, true, false)]
		[System.Xml.Serialization.XmlElement("TurmaId")]
		private long _ssTurmaId;
		public long ssTurmaId {
			get {
				return _ssTurmaId;
			}
			set {
				if ((_ssTurmaId!=value) || OptimizedAttributes[5]) {
					ChangedAttributes[5] = true;
					_ssTurmaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Titulo", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Titulo")]
		private string _ssTitulo;
		public string ssTitulo {
			get {
				return _ssTitulo;
			}
			set {
				if ((_ssTitulo!=value) || OptimizedAttributes[6]) {
					ChangedAttributes[6] = true;
					_ssTitulo = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENDesafioEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(7, true);
			OptimizedAttributes = new BitArray(7, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssStatusDesafio = 0;
			_ssDisciplinaId = 0L;
			_ssDescricao = "";
			_ssTurmaId = 0L;
			_ssTitulo = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Desafio.Id", 0L);
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "Desafio.PessoaId", 0L);
			ssStatusDesafio = r.ReadInteger(index++, "Desafio.StatusDesafio", 0);
			ssDisciplinaId = r.ReadEntityReferenceLongInteger(index++, "Desafio.DisciplinaId", 0L);
			ssDescricao = r.ReadText(index++, "Desafio.Descricao", "");
			ssTurmaId = r.ReadEntityReferenceLongInteger(index++, "Desafio.TurmaId", 0L);
			ssTitulo = r.ReadText(index++, "Desafio.Titulo", "");
			ChangedAttributes = new BitArray(7, false);
			OptimizedAttributes = new BitArray(7, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENDesafioEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENDesafioEntityRecord a, ENDesafioEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			if (a.ssStatusDesafio != b.ssStatusDesafio) return false;
			if (a.ssDisciplinaId != b.ssDisciplinaId) return false;
			if (a.ssDescricao != b.ssDescricao) return false;
			if (a.ssTurmaId != b.ssTurmaId) return false;
			if (a.ssTitulo != b.ssTitulo) return false;
			return true;
		}

		public static bool operator != (ENDesafioEntityRecord a, ENDesafioEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENDesafioEntityRecord)) return false;
			return (this == (ENDesafioEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssPessoaId.GetHashCode()
				^ ssStatusDesafio.GetHashCode()
				^ ssDisciplinaId.GetHashCode()
				^ ssDescricao.GetHashCode()
				^ ssTurmaId.GetHashCode()
				^ ssTitulo.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENDesafioEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(7, true);
			OptimizedAttributes = new BitArray(7, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssStatusDesafio = 0;
			_ssDisciplinaId = 0L;
			_ssDescricao = "";
			_ssTurmaId = 0L;
			_ssTitulo = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssStatusDesafio", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssStatusDesafio' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssStatusDesafio = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDisciplinaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDisciplinaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDisciplinaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDescricao", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDescricao' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDescricao = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssTurmaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssTurmaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssTurmaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssTitulo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssTitulo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssTitulo = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENDesafioEntityRecord Duplicate() {
			ENDesafioEntityRecord t;
			t._ssId = this._ssId;
			t._ssPessoaId = this._ssPessoaId;
			t._ssStatusDesafio = this._ssStatusDesafio;
			t._ssDisciplinaId = this._ssDisciplinaId;
			t._ssDescricao = this._ssDescricao;
			t._ssTurmaId = this._ssTurmaId;
			t._ssTitulo = this._ssTitulo;
			t.ChangedAttributes = new BitArray(7);
			t.OptimizedAttributes = new BitArray(7);
			for (int i = 0; i < 7; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".StatusDesafio")) VarValue.AppendAttribute(recordElem, "StatusDesafio", ssStatusDesafio, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "StatusDesafio");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DisciplinaId")) VarValue.AppendAttribute(recordElem, "DisciplinaId", ssDisciplinaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "DisciplinaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Descricao")) VarValue.AppendAttribute(recordElem, "Descricao", ssDescricao, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Descricao");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".TurmaId")) VarValue.AppendAttribute(recordElem, "TurmaId", ssTurmaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "TurmaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Titulo")) VarValue.AppendAttribute(recordElem, "Titulo", ssTitulo, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Titulo");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			} else if (head == "statusdesafio") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".StatusDesafio")) variable.Value = ssStatusDesafio; else variable.Optimized = true;
			} else if (head == "disciplinaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DisciplinaId")) variable.Value = ssDisciplinaId; else variable.Optimized = true;
			} else if (head == "descricao") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Descricao")) variable.Value = ssDescricao; else variable.Optimized = true;
			} else if (head == "turmaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".TurmaId")) variable.Value = ssTurmaId; else variable.Optimized = true;
			} else if (head == "titulo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Titulo")) variable.Value = ssTitulo; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdStatusDesafio)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdDisciplinaId)) {
				return ChangedAttributes[3];
			} else if (key.Equals(IdDescricao)) {
				return ChangedAttributes[4];
			} else if (key.Equals(IdTurmaId)) {
				return ChangedAttributes[5];
			} else if (key.Equals(IdTitulo)) {
				return ChangedAttributes[6];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdStatusDesafio)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdDisciplinaId)) {
				return OptimizedAttributes[3];
			} else if (key.Equals(IdDescricao)) {
				return OptimizedAttributes[4];
			} else if (key.Equals(IdTurmaId)) {
				return OptimizedAttributes[5];
			} else if (key.Equals(IdTitulo)) {
				return OptimizedAttributes[6];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else if (key == IdStatusDesafio) {
				return ssStatusDesafio;
			} else if (key == IdDisciplinaId) {
				return ssDisciplinaId;
			} else if (key == IdDescricao) {
				return ssDescricao;
			} else if (key == IdTurmaId) {
				return ssTurmaId;
			} else if (key == IdTitulo) {
				return ssTitulo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(7);
			OptimizedAttributes = new BitArray(7);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdPessoaId);
			ssStatusDesafio = (int) other.AttributeGet(IdStatusDesafio);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdStatusDesafio);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdStatusDesafio);
			ssDisciplinaId = (long) other.AttributeGet(IdDisciplinaId);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdDisciplinaId);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdDisciplinaId);
			ssDescricao = (string) other.AttributeGet(IdDescricao);
			ChangedAttributes[4] = other.ChangedAttributeGet(IdDescricao);
			OptimizedAttributes[4] = other.OptimizedAttributeGet(IdDescricao);
			ssTurmaId = (long) other.AttributeGet(IdTurmaId);
			ChangedAttributes[5] = other.ChangedAttributeGet(IdTurmaId);
			OptimizedAttributes[5] = other.OptimizedAttributeGet(IdTurmaId);
			ssTitulo = (string) other.AttributeGet(IdTitulo);
			ChangedAttributes[6] = other.ChangedAttributeGet(IdTitulo);
			OptimizedAttributes[6] = other.OptimizedAttributeGet(IdTitulo);
		}
		public bool IsDefault() {
			ENDesafioEntityRecord defaultStruct = new ENDesafioEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			if (this.ssStatusDesafio != defaultStruct.ssStatusDesafio) return false;
			if (this.ssDisciplinaId != defaultStruct.ssDisciplinaId) return false;
			if (this.ssDescricao != defaultStruct.ssDescricao) return false;
			if (this.ssTurmaId != defaultStruct.ssTurmaId) return false;
			if (this.ssTitulo != defaultStruct.ssTitulo) return false;
			return true;
		}
	} // ENDesafioEntityRecord

	public class ENPessoaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "d7466431-d49f-4cea-aab1-1d2ae91ec7e4", "Pessoa", "`elearning`.`pessoa`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`pessoa`"; 
					}
				} catch {
					return "`elearning`.`pessoa`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENPessoaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "nome", "Nome"
			}
			, { "matricula", "Matricula"
			}
			, { "escolaid", "EscolaId"
			}
			, { "senha", "Senha"
			}
			, { "vinculo", "Vinculo"
			}
			, { "ativo", "Ativo"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENPessoaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENPessoaEntity

	/// <summary>
	/// Entity <code>ENPessoaEntityRecord</code> that represents the Service Studio entity
	///  <code>Pessoa</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Pessoa", "MWRG15_U6kyqsR0q6R7H5A", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`pessoa`", null)]
	[Serializable()]
	public partial struct ENPessoaEntityRecord: ISerializable, ITypedRecord<ENPessoaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*_EsZ_iMyJ0yBVfX+Q9qVnA");
		internal static readonly GlobalObjectKey IdNome = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Q_mBFmzYyky3VlvP3AUcyg");
		internal static readonly GlobalObjectKey IdMatricula = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*TF0CFDgGi06LQi0ofkQyTQ");
		internal static readonly GlobalObjectKey IdEscolaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*LwAJkJeVVke8ZgZoCgpvaA");
		internal static readonly GlobalObjectKey IdSenha = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*RiEaMtsqqk2c07__yF704Q");
		internal static readonly GlobalObjectKey IdVinculo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*WApzTbDdXUqTlmzOVP77gA");
		internal static readonly GlobalObjectKey IdAtivo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*a6qVUBwUpkavE9poinGVOA");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(7, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Nome", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Nome")]
		private string _ssNome;
		public string ssNome {
			get {
				return _ssNome;
			}
			set {
				if ((_ssNome!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssNome = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Matricula", 50, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Matricula")]
		private string _ssMatricula;
		public string ssMatricula {
			get {
				return _ssMatricula;
			}
			set {
				if ((_ssMatricula!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssMatricula = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("EscolaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("EscolaId")]
		private long _ssEscolaId;
		public long ssEscolaId {
			get {
				return _ssEscolaId;
			}
			set {
				if ((_ssEscolaId!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssEscolaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Senha", 64, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Senha")]
		private string _ssSenha;
		public string ssSenha {
			get {
				return _ssSenha;
			}
			set {
				if ((_ssSenha!=value) || OptimizedAttributes[4]) {
					ChangedAttributes[4] = true;
					_ssSenha = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Vinculo", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("Vinculo")]
		private int _ssVinculo;
		public int ssVinculo {
			get {
				return _ssVinculo;
			}
			set {
				if ((_ssVinculo!=value) || OptimizedAttributes[5]) {
					ChangedAttributes[5] = true;
					_ssVinculo = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Ativo", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("Ativo")]
		private bool _ssAtivo;
		public bool ssAtivo {
			get {
				return _ssAtivo;
			}
			set {
				if ((_ssAtivo!=value) || OptimizedAttributes[6]) {
					ChangedAttributes[6] = true;
					_ssAtivo = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENPessoaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(7, true);
			OptimizedAttributes = new BitArray(7, false);
			_ssId = 0L;
			_ssNome = "";
			_ssMatricula = "";
			_ssEscolaId = 0L;
			_ssSenha = "";
			_ssVinculo = 0;
			_ssAtivo = false;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Pessoa.Id", 0L);
			ssNome = r.ReadText(index++, "Pessoa.Nome", "");
			ssMatricula = r.ReadText(index++, "Pessoa.Matricula", "");
			ssEscolaId = r.ReadEntityReferenceLongInteger(index++, "Pessoa.EscolaId", 0L);
			ssSenha = r.ReadText(index++, "Pessoa.Senha", "");
			ssVinculo = r.ReadInteger(index++, "Pessoa.Vinculo", 0);
			ssAtivo = r.ReadBoolean(index++, "Pessoa.Ativo", false);
			ChangedAttributes = new BitArray(7, false);
			OptimizedAttributes = new BitArray(7, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENPessoaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENPessoaEntityRecord a, ENPessoaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssNome != b.ssNome) return false;
			if (a.ssMatricula != b.ssMatricula) return false;
			if (a.ssEscolaId != b.ssEscolaId) return false;
			if (a.ssSenha != b.ssSenha) return false;
			if (a.ssVinculo != b.ssVinculo) return false;
			if (a.ssAtivo != b.ssAtivo) return false;
			return true;
		}

		public static bool operator != (ENPessoaEntityRecord a, ENPessoaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENPessoaEntityRecord)) return false;
			return (this == (ENPessoaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssNome.GetHashCode()
				^ ssMatricula.GetHashCode()
				^ ssEscolaId.GetHashCode()
				^ ssSenha.GetHashCode()
				^ ssVinculo.GetHashCode()
				^ ssAtivo.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENPessoaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(7, true);
			OptimizedAttributes = new BitArray(7, false);
			_ssId = 0L;
			_ssNome = "";
			_ssMatricula = "";
			_ssEscolaId = 0L;
			_ssSenha = "";
			_ssVinculo = 0;
			_ssAtivo = false;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNome = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssMatricula", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssMatricula' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssMatricula = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssEscolaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssEscolaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssEscolaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssSenha", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssSenha' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssSenha = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssVinculo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssVinculo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssVinculo = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAtivo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAtivo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAtivo = (bool) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENPessoaEntityRecord Duplicate() {
			ENPessoaEntityRecord t;
			t._ssId = this._ssId;
			t._ssNome = this._ssNome;
			t._ssMatricula = this._ssMatricula;
			t._ssEscolaId = this._ssEscolaId;
			t._ssSenha = this._ssSenha;
			t._ssVinculo = this._ssVinculo;
			t._ssAtivo = this._ssAtivo;
			t.ChangedAttributes = new BitArray(7);
			t.OptimizedAttributes = new BitArray(7);
			for (int i = 0; i < 7; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Nome")) VarValue.AppendAttribute(recordElem, "Nome", ssNome, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Nome");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Matricula")) VarValue.AppendAttribute(recordElem, "Matricula", ssMatricula, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Matricula");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".EscolaId")) VarValue.AppendAttribute(recordElem, "EscolaId", ssEscolaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "EscolaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Senha")) VarValue.AppendAttribute(recordElem, "Senha", ssSenha, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Senha");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Vinculo")) VarValue.AppendAttribute(recordElem, "Vinculo", ssVinculo, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Vinculo");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Ativo")) VarValue.AppendAttribute(recordElem, "Ativo", ssAtivo, detailLevel, TypeKind.Boolean); else VarValue.AppendOptimizedAttribute(recordElem, "Ativo");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "nome") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Nome")) variable.Value = ssNome; else variable.Optimized = true;
			} else if (head == "matricula") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Matricula")) variable.Value = ssMatricula; else variable.Optimized = true;
			} else if (head == "escolaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".EscolaId")) variable.Value = ssEscolaId; else variable.Optimized = true;
			} else if (head == "senha") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Senha")) variable.Value = ssSenha; else variable.Optimized = true;
			} else if (head == "vinculo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Vinculo")) variable.Value = ssVinculo; else variable.Optimized = true;
			} else if (head == "ativo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Ativo")) variable.Value = ssAtivo; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdMatricula)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdEscolaId)) {
				return ChangedAttributes[3];
			} else if (key.Equals(IdSenha)) {
				return ChangedAttributes[4];
			} else if (key.Equals(IdVinculo)) {
				return ChangedAttributes[5];
			} else if (key.Equals(IdAtivo)) {
				return ChangedAttributes[6];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdMatricula)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdEscolaId)) {
				return OptimizedAttributes[3];
			} else if (key.Equals(IdSenha)) {
				return OptimizedAttributes[4];
			} else if (key.Equals(IdVinculo)) {
				return OptimizedAttributes[5];
			} else if (key.Equals(IdAtivo)) {
				return OptimizedAttributes[6];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdNome) {
				return ssNome;
			} else if (key == IdMatricula) {
				return ssMatricula;
			} else if (key == IdEscolaId) {
				return ssEscolaId;
			} else if (key == IdSenha) {
				return ssSenha;
			} else if (key == IdVinculo) {
				return ssVinculo;
			} else if (key == IdAtivo) {
				return ssAtivo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(7);
			OptimizedAttributes = new BitArray(7);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssNome = (string) other.AttributeGet(IdNome);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdNome);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdNome);
			ssMatricula = (string) other.AttributeGet(IdMatricula);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdMatricula);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdMatricula);
			ssEscolaId = (long) other.AttributeGet(IdEscolaId);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdEscolaId);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdEscolaId);
			ssSenha = (string) other.AttributeGet(IdSenha);
			ChangedAttributes[4] = other.ChangedAttributeGet(IdSenha);
			OptimizedAttributes[4] = other.OptimizedAttributeGet(IdSenha);
			ssVinculo = (int) other.AttributeGet(IdVinculo);
			ChangedAttributes[5] = other.ChangedAttributeGet(IdVinculo);
			OptimizedAttributes[5] = other.OptimizedAttributeGet(IdVinculo);
			ssAtivo = (bool) other.AttributeGet(IdAtivo);
			ChangedAttributes[6] = other.ChangedAttributeGet(IdAtivo);
			OptimizedAttributes[6] = other.OptimizedAttributeGet(IdAtivo);
		}
		public bool IsDefault() {
			ENPessoaEntityRecord defaultStruct = new ENPessoaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssNome != defaultStruct.ssNome) return false;
			if (this.ssMatricula != defaultStruct.ssMatricula) return false;
			if (this.ssEscolaId != defaultStruct.ssEscolaId) return false;
			if (this.ssSenha != defaultStruct.ssSenha) return false;
			if (this.ssVinculo != defaultStruct.ssVinculo) return false;
			if (this.ssAtivo != defaultStruct.ssAtivo) return false;
			return true;
		}
	} // ENPessoaEntityRecord

	public class ENCarrinhoEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "f92d2e53-0382-478b-a489-eeeb2b148de0", "Carrinho", "`elearning`.`carrinho`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`carrinho`"; 
					}
				} catch {
					return "`elearning`.`carrinho`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENCarrinhoEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "conquistaid", "ConquistaId"
			}
			, { "quantidade", "Quantidade"
			}
			, { "pessoaid", "PessoaId"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENCarrinhoEntityConfiguration.GetPhysicalTableName();
		}
	} // ENCarrinhoEntity

	/// <summary>
	/// Entity <code>ENCarrinhoEntityRecord</code> that represents the Service Studio entity
	///  <code>Carrinho</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Carrinho", "Uy4t+YIDi0ekie7rKxSN4A", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`carrinho`", null)]
	[Serializable()]
	public partial struct ENCarrinhoEntityRecord: ISerializable, ITypedRecord<ENCarrinhoEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*36wvvGuLukG_Mh3cudpglQ");
		internal static readonly GlobalObjectKey IdConquistaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*xxURTmLMSkifW3QxoxU48Q");
		internal static readonly GlobalObjectKey IdQuantidade = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*fmd271V7YE2FxIwi4Gp12g");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*n3bccA2kn0iYX1Y45sd_Ew");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ConquistaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("ConquistaId")]
		private long _ssConquistaId;
		public long ssConquistaId {
			get {
				return _ssConquistaId;
			}
			set {
				if ((_ssConquistaId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssConquistaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Quantidade", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("Quantidade")]
		private int _ssQuantidade;
		public int ssQuantidade {
			get {
				return _ssQuantidade;
			}
			set {
				if ((_ssQuantidade!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssQuantidade = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssPessoaId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENCarrinhoEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssConquistaId = 0L;
			_ssQuantidade = 0;
			_ssPessoaId = 0L;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Carrinho.Id", 0L);
			ssConquistaId = r.ReadEntityReferenceLongInteger(index++, "Carrinho.ConquistaId", 0L);
			ssQuantidade = r.ReadInteger(index++, "Carrinho.Quantidade", 0);
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "Carrinho.PessoaId", 0L);
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENCarrinhoEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENCarrinhoEntityRecord a, ENCarrinhoEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssConquistaId != b.ssConquistaId) return false;
			if (a.ssQuantidade != b.ssQuantidade) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			return true;
		}

		public static bool operator != (ENCarrinhoEntityRecord a, ENCarrinhoEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENCarrinhoEntityRecord)) return false;
			return (this == (ENCarrinhoEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssConquistaId.GetHashCode()
				^ ssQuantidade.GetHashCode()
				^ ssPessoaId.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENCarrinhoEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssConquistaId = 0L;
			_ssQuantidade = 0;
			_ssPessoaId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssConquistaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssConquistaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssConquistaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssQuantidade", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssQuantidade' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssQuantidade = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENCarrinhoEntityRecord Duplicate() {
			ENCarrinhoEntityRecord t;
			t._ssId = this._ssId;
			t._ssConquistaId = this._ssConquistaId;
			t._ssQuantidade = this._ssQuantidade;
			t._ssPessoaId = this._ssPessoaId;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ConquistaId")) VarValue.AppendAttribute(recordElem, "ConquistaId", ssConquistaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "ConquistaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Quantidade")) VarValue.AppendAttribute(recordElem, "Quantidade", ssQuantidade, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Quantidade");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "conquistaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ConquistaId")) variable.Value = ssConquistaId; else variable.Optimized = true;
			} else if (head == "quantidade") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Quantidade")) variable.Value = ssQuantidade; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdConquistaId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdQuantidade)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdConquistaId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdQuantidade)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdConquistaId) {
				return ssConquistaId;
			} else if (key == IdQuantidade) {
				return ssQuantidade;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssConquistaId = (long) other.AttributeGet(IdConquistaId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdConquistaId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdConquistaId);
			ssQuantidade = (int) other.AttributeGet(IdQuantidade);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdQuantidade);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdQuantidade);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdPessoaId);
		}
		public bool IsDefault() {
			ENCarrinhoEntityRecord defaultStruct = new ENCarrinhoEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssConquistaId != defaultStruct.ssConquistaId) return false;
			if (this.ssQuantidade != defaultStruct.ssQuantidade) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			return true;
		}
	} // ENCarrinhoEntityRecord

	public class ENDisciplinaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "35d6f2fe-6d66-4ba8-af63-fdefa5fac9a0", "Disciplina", "`elearning`.`disciplina`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`disciplina`"; 
					}
				} catch {
					return "`elearning`.`disciplina`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENDisciplinaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "nome", "Nome"
			}
			, { "escolaid", "EscolaId"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENDisciplinaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENDisciplinaEntity

	/// <summary>
	/// Entity <code>ENDisciplinaEntityRecord</code> that represents the Service Studio entity
	///  <code>Disciplina</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Disciplina", "_vLWNWZtqEuvY_3vpfrJoA", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`disciplina`", null)]
	[Serializable()]
	public partial struct ENDisciplinaEntityRecord: ISerializable, ITypedRecord<ENDisciplinaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*6JfQmE6lC0i9XgUNt2s3YA");
		internal static readonly GlobalObjectKey IdNome = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*1D56Ym3bZUmeNBVyhdBL+w");
		internal static readonly GlobalObjectKey IdEscolaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*4a9EuQDGGEqluiW2RSPs+A");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(3, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Nome", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Nome")]
		private string _ssNome;
		public string ssNome {
			get {
				return _ssNome;
			}
			set {
				if ((_ssNome!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssNome = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("EscolaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("EscolaId")]
		private long _ssEscolaId;
		public long ssEscolaId {
			get {
				return _ssEscolaId;
			}
			set {
				if ((_ssEscolaId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssEscolaId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENDisciplinaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssNome = "";
			_ssEscolaId = 0L;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Disciplina.Id", 0L);
			ssNome = r.ReadText(index++, "Disciplina.Nome", "");
			ssEscolaId = r.ReadEntityReferenceLongInteger(index++, "Disciplina.EscolaId", 0L);
			ChangedAttributes = new BitArray(3, false);
			OptimizedAttributes = new BitArray(3, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENDisciplinaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENDisciplinaEntityRecord a, ENDisciplinaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssNome != b.ssNome) return false;
			if (a.ssEscolaId != b.ssEscolaId) return false;
			return true;
		}

		public static bool operator != (ENDisciplinaEntityRecord a, ENDisciplinaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENDisciplinaEntityRecord)) return false;
			return (this == (ENDisciplinaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssNome.GetHashCode()
				^ ssEscolaId.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENDisciplinaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssNome = "";
			_ssEscolaId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNome = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssEscolaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssEscolaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssEscolaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENDisciplinaEntityRecord Duplicate() {
			ENDisciplinaEntityRecord t;
			t._ssId = this._ssId;
			t._ssNome = this._ssNome;
			t._ssEscolaId = this._ssEscolaId;
			t.ChangedAttributes = new BitArray(3);
			t.OptimizedAttributes = new BitArray(3);
			for (int i = 0; i < 3; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Nome")) VarValue.AppendAttribute(recordElem, "Nome", ssNome, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Nome");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".EscolaId")) VarValue.AppendAttribute(recordElem, "EscolaId", ssEscolaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "EscolaId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "nome") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Nome")) variable.Value = ssNome; else variable.Optimized = true;
			} else if (head == "escolaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".EscolaId")) variable.Value = ssEscolaId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdEscolaId)) {
				return ChangedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdEscolaId)) {
				return OptimizedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdNome) {
				return ssNome;
			} else if (key == IdEscolaId) {
				return ssEscolaId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(3);
			OptimizedAttributes = new BitArray(3);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssNome = (string) other.AttributeGet(IdNome);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdNome);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdNome);
			ssEscolaId = (long) other.AttributeGet(IdEscolaId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdEscolaId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdEscolaId);
		}
		public bool IsDefault() {
			ENDisciplinaEntityRecord defaultStruct = new ENDisciplinaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssNome != defaultStruct.ssNome) return false;
			if (this.ssEscolaId != defaultStruct.ssEscolaId) return false;
			return true;
		}
	} // ENDisciplinaEntityRecord

	public class ENPessoaDesafioEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "8c33fcad-1d6d-4664-9331-825dc55a039d", "PessoaDesafio", "`elearning`.`pessoa_desafio`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`pessoa_desafio`"; 
					}
				} catch {
					return "`elearning`.`pessoa_desafio`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENPessoaDesafioEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "pessoaid", "PessoaId"
			}
			, { "desafioid", "DesafioId"
			}
			, { "statusdesafio", "StatusDesafio"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENPessoaDesafioEntityConfiguration.GetPhysicalTableName();
		}
	} // ENPessoaDesafioEntity

	/// <summary>
	/// Entity <code>ENPessoaDesafioEntityRecord</code> that represents the Service Studio entity
	///  <code>PessoaDesafio</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("PessoaDesafio", "rfwzjG0dZEaTMYJdxVoDnQ", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`pessoa_desafio`", null)]
	[Serializable()]
	public partial struct ENPessoaDesafioEntityRecord: ISerializable, ITypedRecord<ENPessoaDesafioEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*2G4zNVx8kEOnHRiTAZ1Ymg");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*iw1T3sf_JUen1KXTo+BfQQ");
		internal static readonly GlobalObjectKey IdDesafioId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*ZxEzvdjjPU6xFrFwIUXxSQ");
		internal static readonly GlobalObjectKey IdStatusDesafio = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*2PUANxAfgUSZqruIQJtHbA");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssPessoaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DesafioId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("DesafioId")]
		private long _ssDesafioId;
		public long ssDesafioId {
			get {
				return _ssDesafioId;
			}
			set {
				if ((_ssDesafioId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssDesafioId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("StatusDesafio", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("StatusDesafio")]
		private int _ssStatusDesafio;
		public int ssStatusDesafio {
			get {
				return _ssStatusDesafio;
			}
			set {
				if ((_ssStatusDesafio!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssStatusDesafio = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENPessoaDesafioEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssDesafioId = 0L;
			_ssStatusDesafio = 0;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "PessoaDesafio.Id", 0L);
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "PessoaDesafio.PessoaId", 0L);
			ssDesafioId = r.ReadEntityReferenceLongInteger(index++, "PessoaDesafio.DesafioId", 0L);
			ssStatusDesafio = r.ReadInteger(index++, "PessoaDesafio.StatusDesafio", 0);
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENPessoaDesafioEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENPessoaDesafioEntityRecord a, ENPessoaDesafioEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			if (a.ssDesafioId != b.ssDesafioId) return false;
			if (a.ssStatusDesafio != b.ssStatusDesafio) return false;
			return true;
		}

		public static bool operator != (ENPessoaDesafioEntityRecord a, ENPessoaDesafioEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENPessoaDesafioEntityRecord)) return false;
			return (this == (ENPessoaDesafioEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssPessoaId.GetHashCode()
				^ ssDesafioId.GetHashCode()
				^ ssStatusDesafio.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENPessoaDesafioEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssDesafioId = 0L;
			_ssStatusDesafio = 0;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDesafioId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDesafioId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDesafioId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssStatusDesafio", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssStatusDesafio' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssStatusDesafio = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENPessoaDesafioEntityRecord Duplicate() {
			ENPessoaDesafioEntityRecord t;
			t._ssId = this._ssId;
			t._ssPessoaId = this._ssPessoaId;
			t._ssDesafioId = this._ssDesafioId;
			t._ssStatusDesafio = this._ssStatusDesafio;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DesafioId")) VarValue.AppendAttribute(recordElem, "DesafioId", ssDesafioId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "DesafioId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".StatusDesafio")) VarValue.AppendAttribute(recordElem, "StatusDesafio", ssStatusDesafio, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "StatusDesafio");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			} else if (head == "desafioid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DesafioId")) variable.Value = ssDesafioId; else variable.Optimized = true;
			} else if (head == "statusdesafio") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".StatusDesafio")) variable.Value = ssStatusDesafio; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdDesafioId)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdStatusDesafio)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdDesafioId)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdStatusDesafio)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else if (key == IdDesafioId) {
				return ssDesafioId;
			} else if (key == IdStatusDesafio) {
				return ssStatusDesafio;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdPessoaId);
			ssDesafioId = (long) other.AttributeGet(IdDesafioId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdDesafioId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdDesafioId);
			ssStatusDesafio = (int) other.AttributeGet(IdStatusDesafio);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdStatusDesafio);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdStatusDesafio);
		}
		public bool IsDefault() {
			ENPessoaDesafioEntityRecord defaultStruct = new ENPessoaDesafioEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			if (this.ssDesafioId != defaultStruct.ssDesafioId) return false;
			if (this.ssStatusDesafio != defaultStruct.ssStatusDesafio) return false;
			return true;
		}
	} // ENPessoaDesafioEntityRecord

	public class ENAtributoEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "2ac193d2-b9b8-47d2-a97c-e321737a8c20", "Atributo", "`elearning`.`atributo`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`atributo`"; 
					}
				} catch {
					return "`elearning`.`atributo`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENAtributoEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "nome", "Nome"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENAtributoEntityConfiguration.GetPhysicalTableName();
		}
	} // ENAtributoEntity

	/// <summary>
	/// Entity <code>ENAtributoEntityRecord</code> that represents the Service Studio entity
	///  <code>Atributo</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Atributo", "0pPBKri50kepfOMhc3qMIA", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`atributo`", null)]
	[Serializable()]
	public partial struct ENAtributoEntityRecord: ISerializable, ITypedRecord<ENAtributoEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Jtru_SQnr0+6bvPIwHMoqA");
		internal static readonly GlobalObjectKey IdNome = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Cbz2luSX2kGTC85f9JJMLA");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(2, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Nome", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Nome")]
		private string _ssNome;
		public string ssNome {
			get {
				return _ssNome;
			}
			set {
				if ((_ssNome!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssNome = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENAtributoEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0L;
			_ssNome = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Atributo.Id", 0L);
			ssNome = r.ReadText(index++, "Atributo.Nome", "");
			ChangedAttributes = new BitArray(2, false);
			OptimizedAttributes = new BitArray(2, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENAtributoEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENAtributoEntityRecord a, ENAtributoEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssNome != b.ssNome) return false;
			return true;
		}

		public static bool operator != (ENAtributoEntityRecord a, ENAtributoEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENAtributoEntityRecord)) return false;
			return (this == (ENAtributoEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssNome.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENAtributoEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0L;
			_ssNome = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNome = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENAtributoEntityRecord Duplicate() {
			ENAtributoEntityRecord t;
			t._ssId = this._ssId;
			t._ssNome = this._ssNome;
			t.ChangedAttributes = new BitArray(2);
			t.OptimizedAttributes = new BitArray(2);
			for (int i = 0; i < 2; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Nome")) VarValue.AppendAttribute(recordElem, "Nome", ssNome, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Nome");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "nome") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Nome")) variable.Value = ssNome; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return ChangedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return OptimizedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdNome) {
				return ssNome;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(2);
			OptimizedAttributes = new BitArray(2);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssNome = (string) other.AttributeGet(IdNome);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdNome);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdNome);
		}
		public bool IsDefault() {
			ENAtributoEntityRecord defaultStruct = new ENAtributoEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssNome != defaultStruct.ssNome) return false;
			return true;
		}
	} // ENAtributoEntityRecord

	public class ENTurmaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "5e5008e3-ba9d-4ecc-b0ab-e4f103b5f559", "Turma", "`elearning`.`turma`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`turma`"; 
					}
				} catch {
					return "`elearning`.`turma`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENTurmaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "nome", "Nome"
			}
			, { "codigo", "Codigo"
			}
			, { "escolaid", "EscolaId"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENTurmaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENTurmaEntity

	/// <summary>
	/// Entity <code>ENTurmaEntityRecord</code> that represents the Service Studio entity
	///  <code>Turma</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Turma", "4whQXp26zE6wq+TxA7X1WQ", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`turma`", null)]
	[Serializable()]
	public partial struct ENTurmaEntityRecord: ISerializable, ITypedRecord<ENTurmaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*j2dheypK4k2umprGTgtZsg");
		internal static readonly GlobalObjectKey IdNome = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*TfeyW69t2k2MDT1Fzmqn5g");
		internal static readonly GlobalObjectKey IdCodigo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*e_ioMMj88ESMi5Ypfei0Ww");
		internal static readonly GlobalObjectKey IdEscolaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*JFjPqFFHy0O19EZnmv2DUw");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Nome", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Nome")]
		private string _ssNome;
		public string ssNome {
			get {
				return _ssNome;
			}
			set {
				if ((_ssNome!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssNome = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Codigo", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Codigo")]
		private string _ssCodigo;
		public string ssCodigo {
			get {
				return _ssCodigo;
			}
			set {
				if ((_ssCodigo!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssCodigo = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("EscolaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("EscolaId")]
		private long _ssEscolaId;
		public long ssEscolaId {
			get {
				return _ssEscolaId;
			}
			set {
				if ((_ssEscolaId!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssEscolaId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENTurmaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssNome = "";
			_ssCodigo = "";
			_ssEscolaId = 0L;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Turma.Id", 0L);
			ssNome = r.ReadText(index++, "Turma.Nome", "");
			ssCodigo = r.ReadText(index++, "Turma.Codigo", "");
			ssEscolaId = r.ReadEntityReferenceLongInteger(index++, "Turma.EscolaId", 0L);
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENTurmaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENTurmaEntityRecord a, ENTurmaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssNome != b.ssNome) return false;
			if (a.ssCodigo != b.ssCodigo) return false;
			if (a.ssEscolaId != b.ssEscolaId) return false;
			return true;
		}

		public static bool operator != (ENTurmaEntityRecord a, ENTurmaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENTurmaEntityRecord)) return false;
			return (this == (ENTurmaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssNome.GetHashCode()
				^ ssCodigo.GetHashCode()
				^ ssEscolaId.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENTurmaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssNome = "";
			_ssCodigo = "";
			_ssEscolaId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNome = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssCodigo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssCodigo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssCodigo = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssEscolaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssEscolaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssEscolaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENTurmaEntityRecord Duplicate() {
			ENTurmaEntityRecord t;
			t._ssId = this._ssId;
			t._ssNome = this._ssNome;
			t._ssCodigo = this._ssCodigo;
			t._ssEscolaId = this._ssEscolaId;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Nome")) VarValue.AppendAttribute(recordElem, "Nome", ssNome, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Nome");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Codigo")) VarValue.AppendAttribute(recordElem, "Codigo", ssCodigo, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Codigo");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".EscolaId")) VarValue.AppendAttribute(recordElem, "EscolaId", ssEscolaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "EscolaId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "nome") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Nome")) variable.Value = ssNome; else variable.Optimized = true;
			} else if (head == "codigo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Codigo")) variable.Value = ssCodigo; else variable.Optimized = true;
			} else if (head == "escolaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".EscolaId")) variable.Value = ssEscolaId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdCodigo)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdEscolaId)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdCodigo)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdEscolaId)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdNome) {
				return ssNome;
			} else if (key == IdCodigo) {
				return ssCodigo;
			} else if (key == IdEscolaId) {
				return ssEscolaId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssNome = (string) other.AttributeGet(IdNome);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdNome);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdNome);
			ssCodigo = (string) other.AttributeGet(IdCodigo);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdCodigo);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdCodigo);
			ssEscolaId = (long) other.AttributeGet(IdEscolaId);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdEscolaId);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdEscolaId);
		}
		public bool IsDefault() {
			ENTurmaEntityRecord defaultStruct = new ENTurmaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssNome != defaultStruct.ssNome) return false;
			if (this.ssCodigo != defaultStruct.ssCodigo) return false;
			if (this.ssEscolaId != defaultStruct.ssEscolaId) return false;
			return true;
		}
	} // ENTurmaEntityRecord

	public class ENConquistaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "889ee94c-a595-4ae8-89f2-45c4584e4cdf", "Conquista", "`elearning`.`conquista`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`conquista`"; 
					}
				} catch {
					return "`elearning`.`conquista`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENConquistaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "atributoid", "AtributoId"
			}
			, { "valor", "Valor"
			}
			, { "ativo", "Ativo"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENConquistaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENConquistaEntity

	/// <summary>
	/// Entity <code>ENConquistaEntityRecord</code> that represents the Service Studio entity
	///  <code>Conquista</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Conquista", "TOmeiJWl6EqJ8kXEWE5M3w", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`conquista`", null)]
	[Serializable()]
	public partial struct ENConquistaEntityRecord: ISerializable, ITypedRecord<ENConquistaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*L6XN4M5ugkW5S4l_DMq9DQ");
		internal static readonly GlobalObjectKey IdAtributoId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Eva6WpZwrkuJIokuU3YFng");
		internal static readonly GlobalObjectKey IdValor = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*gNJ3snTKa0ClMIx338vdEQ");
		internal static readonly GlobalObjectKey IdAtivo = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*hUkdpz2x2UGM7Ccar_LAlw");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(4, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("AtributoId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("AtributoId")]
		private long _ssAtributoId;
		public long ssAtributoId {
			get {
				return _ssAtributoId;
			}
			set {
				if ((_ssAtributoId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssAtributoId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Valor", 20, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Valor")]
		private string _ssValor;
		public string ssValor {
			get {
				return _ssValor;
			}
			set {
				if ((_ssValor!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssValor = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Ativo", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("Ativo")]
		private bool _ssAtivo;
		public bool ssAtivo {
			get {
				return _ssAtivo;
			}
			set {
				if ((_ssAtivo!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssAtivo = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENConquistaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssValor = "";
			_ssAtivo = false;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Conquista.Id", 0L);
			ssAtributoId = r.ReadEntityReferenceLongInteger(index++, "Conquista.AtributoId", 0L);
			ssValor = r.ReadText(index++, "Conquista.Valor", "");
			ssAtivo = r.ReadBoolean(index++, "Conquista.Ativo", false);
			ChangedAttributes = new BitArray(4, false);
			OptimizedAttributes = new BitArray(4, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENConquistaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENConquistaEntityRecord a, ENConquistaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssAtributoId != b.ssAtributoId) return false;
			if (a.ssValor != b.ssValor) return false;
			if (a.ssAtivo != b.ssAtivo) return false;
			return true;
		}

		public static bool operator != (ENConquistaEntityRecord a, ENConquistaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENConquistaEntityRecord)) return false;
			return (this == (ENConquistaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssAtributoId.GetHashCode()
				^ ssValor.GetHashCode()
				^ ssAtivo.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENConquistaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(4, true);
			OptimizedAttributes = new BitArray(4, false);
			_ssId = 0L;
			_ssAtributoId = 0L;
			_ssValor = "";
			_ssAtivo = false;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAtributoId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAtributoId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAtributoId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssValor", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssValor' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssValor = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAtivo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAtivo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAtivo = (bool) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENConquistaEntityRecord Duplicate() {
			ENConquistaEntityRecord t;
			t._ssId = this._ssId;
			t._ssAtributoId = this._ssAtributoId;
			t._ssValor = this._ssValor;
			t._ssAtivo = this._ssAtivo;
			t.ChangedAttributes = new BitArray(4);
			t.OptimizedAttributes = new BitArray(4);
			for (int i = 0; i < 4; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".AtributoId")) VarValue.AppendAttribute(recordElem, "AtributoId", ssAtributoId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "AtributoId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Valor")) VarValue.AppendAttribute(recordElem, "Valor", ssValor, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Valor");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Ativo")) VarValue.AppendAttribute(recordElem, "Ativo", ssAtivo, detailLevel, TypeKind.Boolean); else VarValue.AppendOptimizedAttribute(recordElem, "Ativo");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "atributoid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".AtributoId")) variable.Value = ssAtributoId; else variable.Optimized = true;
			} else if (head == "valor") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Valor")) variable.Value = ssValor; else variable.Optimized = true;
			} else if (head == "ativo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Ativo")) variable.Value = ssAtivo; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdValor)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdAtivo)) {
				return ChangedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdAtributoId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdValor)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdAtivo)) {
				return OptimizedAttributes[3];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdAtributoId) {
				return ssAtributoId;
			} else if (key == IdValor) {
				return ssValor;
			} else if (key == IdAtivo) {
				return ssAtivo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(4);
			OptimizedAttributes = new BitArray(4);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssAtributoId = (long) other.AttributeGet(IdAtributoId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdAtributoId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdAtributoId);
			ssValor = (string) other.AttributeGet(IdValor);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdValor);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdValor);
			ssAtivo = (bool) other.AttributeGet(IdAtivo);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdAtivo);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdAtivo);
		}
		public bool IsDefault() {
			ENConquistaEntityRecord defaultStruct = new ENConquistaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssAtributoId != defaultStruct.ssAtributoId) return false;
			if (this.ssValor != defaultStruct.ssValor) return false;
			if (this.ssAtivo != defaultStruct.ssAtivo) return false;
			return true;
		}
	} // ENConquistaEntityRecord

	public class ENHistoricoCompraEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "3469472b-94a2-4ab9-a3d7-f1d2fc5f91fa", "HistoricoCompra", "`elearning`.`historico_compra`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`historico_compra`"; 
					}
				} catch {
					return "`elearning`.`historico_compra`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENHistoricoCompraEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "conquistaid", "ConquistaId"
			}
			, { "quantidade", "Quantidade"
			}
			, { "valor", "Valor"
			}
			, { "datacompra", "DataCompra"
			}
			, { "pessoaid", "PessoaId"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENHistoricoCompraEntityConfiguration.GetPhysicalTableName();
		}
	} // ENHistoricoCompraEntity

	/// <summary>
	/// Entity <code>ENHistoricoCompraEntityRecord</code> that represents the Service Studio entity
	///  <code>HistoricoCompra</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("HistoricoCompra", "K0dpNKKUuUqj1_HS_F+R+g", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`historico_compra`", null)]
	[Serializable()]
	public partial struct ENHistoricoCompraEntityRecord: ISerializable, ITypedRecord<ENHistoricoCompraEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*w9mIQkoBGkWqoojBJTf78g");
		internal static readonly GlobalObjectKey IdConquistaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*WqIf0uQHi0qCGu35FX8jnA");
		internal static readonly GlobalObjectKey IdQuantidade = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*B0kaAhiTWEan9HV3DqRJXA");
		internal static readonly GlobalObjectKey IdValor = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*6z7rbvl7T02vuLa77wUvdA");
		internal static readonly GlobalObjectKey IdDataCompra = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*U8u8Hd2Mrkud7MoRow8WhQ");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*RMHmBcjDnEWyIQ6C2OTLww");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(6, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ConquistaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("ConquistaId")]
		private long _ssConquistaId;
		public long ssConquistaId {
			get {
				return _ssConquistaId;
			}
			set {
				if ((_ssConquistaId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssConquistaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Quantidade", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("Quantidade")]
		private int _ssQuantidade;
		public int ssQuantidade {
			get {
				return _ssQuantidade;
			}
			set {
				if ((_ssQuantidade!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssQuantidade = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Valor", 20, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Valor")]
		private string _ssValor;
		public string ssValor {
			get {
				return _ssValor;
			}
			set {
				if ((_ssValor!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssValor = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DataCompra", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("DataCompra")]
		private DateTime _ssDataCompra;
		public DateTime ssDataCompra {
			get {
				return _ssDataCompra;
			}
			set {
				if ((_ssDataCompra!=value) || OptimizedAttributes[4]) {
					ChangedAttributes[4] = true;
					_ssDataCompra = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, false)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[5]) {
					ChangedAttributes[5] = true;
					_ssPessoaId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENHistoricoCompraEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(6, true);
			OptimizedAttributes = new BitArray(6, false);
			_ssId = 0L;
			_ssConquistaId = 0L;
			_ssQuantidade = 0;
			_ssValor = "";
			_ssDataCompra = new DateTime(1900, 1, 1, 0, 0, 0);
			_ssPessoaId = 0L;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "HistoricoCompra.Id", 0L);
			ssConquistaId = r.ReadEntityReferenceLongInteger(index++, "HistoricoCompra.ConquistaId", 0L);
			ssQuantidade = r.ReadInteger(index++, "HistoricoCompra.Quantidade", 0);
			ssValor = r.ReadText(index++, "HistoricoCompra.Valor", "");
			ssDataCompra = r.ReadDateTime(index++, "HistoricoCompra.DataCompra", new DateTime(1900, 1, 1, 0, 0, 0));
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "HistoricoCompra.PessoaId", 0L);
			ChangedAttributes = new BitArray(6, false);
			OptimizedAttributes = new BitArray(6, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENHistoricoCompraEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENHistoricoCompraEntityRecord a, ENHistoricoCompraEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssConquistaId != b.ssConquistaId) return false;
			if (a.ssQuantidade != b.ssQuantidade) return false;
			if (a.ssValor != b.ssValor) return false;
			if (a.ssDataCompra != b.ssDataCompra) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			return true;
		}

		public static bool operator != (ENHistoricoCompraEntityRecord a, ENHistoricoCompraEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENHistoricoCompraEntityRecord)) return false;
			return (this == (ENHistoricoCompraEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssConquistaId.GetHashCode()
				^ ssQuantidade.GetHashCode()
				^ ssValor.GetHashCode()
				^ ssDataCompra.GetHashCode()
				^ ssPessoaId.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENHistoricoCompraEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(6, true);
			OptimizedAttributes = new BitArray(6, false);
			_ssId = 0L;
			_ssConquistaId = 0L;
			_ssQuantidade = 0;
			_ssValor = "";
			_ssDataCompra = new DateTime(1900, 1, 1, 0, 0, 0);
			_ssPessoaId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssConquistaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssConquistaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssConquistaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssQuantidade", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssQuantidade' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssQuantidade = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssValor", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssValor' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssValor = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDataCompra", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDataCompra' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDataCompra = (DateTime) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENHistoricoCompraEntityRecord Duplicate() {
			ENHistoricoCompraEntityRecord t;
			t._ssId = this._ssId;
			t._ssConquistaId = this._ssConquistaId;
			t._ssQuantidade = this._ssQuantidade;
			t._ssValor = this._ssValor;
			t._ssDataCompra = this._ssDataCompra;
			t._ssPessoaId = this._ssPessoaId;
			t.ChangedAttributes = new BitArray(6);
			t.OptimizedAttributes = new BitArray(6);
			for (int i = 0; i < 6; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ConquistaId")) VarValue.AppendAttribute(recordElem, "ConquistaId", ssConquistaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "ConquistaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Quantidade")) VarValue.AppendAttribute(recordElem, "Quantidade", ssQuantidade, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Quantidade");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Valor")) VarValue.AppendAttribute(recordElem, "Valor", ssValor, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Valor");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DataCompra")) VarValue.AppendAttribute(recordElem, "DataCompra", ssDataCompra, detailLevel, TypeKind.DateTime); else VarValue.AppendOptimizedAttribute(recordElem, "DataCompra");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "conquistaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ConquistaId")) variable.Value = ssConquistaId; else variable.Optimized = true;
			} else if (head == "quantidade") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Quantidade")) variable.Value = ssQuantidade; else variable.Optimized = true;
			} else if (head == "valor") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Valor")) variable.Value = ssValor; else variable.Optimized = true;
			} else if (head == "datacompra") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DataCompra")) variable.Value = ssDataCompra; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdConquistaId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdQuantidade)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdValor)) {
				return ChangedAttributes[3];
			} else if (key.Equals(IdDataCompra)) {
				return ChangedAttributes[4];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[5];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdConquistaId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdQuantidade)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdValor)) {
				return OptimizedAttributes[3];
			} else if (key.Equals(IdDataCompra)) {
				return OptimizedAttributes[4];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[5];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdConquistaId) {
				return ssConquistaId;
			} else if (key == IdQuantidade) {
				return ssQuantidade;
			} else if (key == IdValor) {
				return ssValor;
			} else if (key == IdDataCompra) {
				return ssDataCompra;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(6);
			OptimizedAttributes = new BitArray(6);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssConquistaId = (long) other.AttributeGet(IdConquistaId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdConquistaId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdConquistaId);
			ssQuantidade = (int) other.AttributeGet(IdQuantidade);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdQuantidade);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdQuantidade);
			ssValor = (string) other.AttributeGet(IdValor);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdValor);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdValor);
			ssDataCompra = (DateTime) other.AttributeGet(IdDataCompra);
			ChangedAttributes[4] = other.ChangedAttributeGet(IdDataCompra);
			OptimizedAttributes[4] = other.OptimizedAttributeGet(IdDataCompra);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[5] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[5] = other.OptimizedAttributeGet(IdPessoaId);
		}
		public bool IsDefault() {
			ENHistoricoCompraEntityRecord defaultStruct = new ENHistoricoCompraEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssConquistaId != defaultStruct.ssConquistaId) return false;
			if (this.ssQuantidade != defaultStruct.ssQuantidade) return false;
			if (this.ssValor != defaultStruct.ssValor) return false;
			if (this.ssDataCompra != defaultStruct.ssDataCompra) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			return true;
		}
	} // ENHistoricoCompraEntityRecord

	public class ENAlunoTurmaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "b94b93fe-2de0-4f64-aab1-430ee1d2e629", "AlunoTurma", "`elearning`.`aluno_turma`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`aluno_turma`"; 
					}
				} catch {
					return "`elearning`.`aluno_turma`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENAlunoTurmaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "pessoaid", "PessoaId"
			}
			, { "turmaid", "TurmaId"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENAlunoTurmaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENAlunoTurmaEntity

	/// <summary>
	/// Entity <code>ENAlunoTurmaEntityRecord</code> that represents the Service Studio entity
	///  <code>AlunoTurma</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("AlunoTurma", "_pNLueAtZE+qsUMO4dLmKQ", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`aluno_turma`", null)]
	[Serializable()]
	public partial struct ENAlunoTurmaEntityRecord: ISerializable, ITypedRecord<ENAlunoTurmaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*WV70F5eZHkmRA_723+S31g");
		internal static readonly GlobalObjectKey IdPessoaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*yOhzDh86_kir0eULESX_ag");
		internal static readonly GlobalObjectKey IdTurmaId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*VBvSg6JNhUyBvMdzEqxDKQ");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(3, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PessoaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("PessoaId")]
		private long _ssPessoaId;
		public long ssPessoaId {
			get {
				return _ssPessoaId;
			}
			set {
				if ((_ssPessoaId!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssPessoaId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("TurmaId", 0, false, false, true, true)]
		[System.Xml.Serialization.XmlElement("TurmaId")]
		private long _ssTurmaId;
		public long ssTurmaId {
			get {
				return _ssTurmaId;
			}
			set {
				if ((_ssTurmaId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssTurmaId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENAlunoTurmaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssTurmaId = 0L;
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "AlunoTurma.Id", 0L);
			ssPessoaId = r.ReadEntityReferenceLongInteger(index++, "AlunoTurma.PessoaId", 0L);
			ssTurmaId = r.ReadEntityReferenceLongInteger(index++, "AlunoTurma.TurmaId", 0L);
			ChangedAttributes = new BitArray(3, false);
			OptimizedAttributes = new BitArray(3, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENAlunoTurmaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENAlunoTurmaEntityRecord a, ENAlunoTurmaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssPessoaId != b.ssPessoaId) return false;
			if (a.ssTurmaId != b.ssTurmaId) return false;
			return true;
		}

		public static bool operator != (ENAlunoTurmaEntityRecord a, ENAlunoTurmaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENAlunoTurmaEntityRecord)) return false;
			return (this == (ENAlunoTurmaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssPessoaId.GetHashCode()
				^ ssTurmaId.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENAlunoTurmaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssId = 0L;
			_ssPessoaId = 0L;
			_ssTurmaId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPessoaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPessoaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPessoaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssTurmaId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssTurmaId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssTurmaId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENAlunoTurmaEntityRecord Duplicate() {
			ENAlunoTurmaEntityRecord t;
			t._ssId = this._ssId;
			t._ssPessoaId = this._ssPessoaId;
			t._ssTurmaId = this._ssTurmaId;
			t.ChangedAttributes = new BitArray(3);
			t.OptimizedAttributes = new BitArray(3);
			for (int i = 0; i < 3; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PessoaId")) VarValue.AppendAttribute(recordElem, "PessoaId", ssPessoaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "PessoaId");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".TurmaId")) VarValue.AppendAttribute(recordElem, "TurmaId", ssTurmaId, detailLevel, TypeKind.EntityReferenceLongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "TurmaId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "pessoaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaId")) variable.Value = ssPessoaId; else variable.Optimized = true;
			} else if (head == "turmaid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".TurmaId")) variable.Value = ssTurmaId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdTurmaId)) {
				return ChangedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdPessoaId)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdTurmaId)) {
				return OptimizedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdPessoaId) {
				return ssPessoaId;
			} else if (key == IdTurmaId) {
				return ssTurmaId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(3);
			OptimizedAttributes = new BitArray(3);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssPessoaId = (long) other.AttributeGet(IdPessoaId);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdPessoaId);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdPessoaId);
			ssTurmaId = (long) other.AttributeGet(IdTurmaId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdTurmaId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdTurmaId);
		}
		public bool IsDefault() {
			ENAlunoTurmaEntityRecord defaultStruct = new ENAlunoTurmaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssPessoaId != defaultStruct.ssPessoaId) return false;
			if (this.ssTurmaId != defaultStruct.ssTurmaId) return false;
			return true;
		}
	} // ENAlunoTurmaEntityRecord

	public class ENEscolaEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "ab1f080d-d4d1-4190-89c8-8905fca258ee", "Escola", "`elearning`.`escola`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`escola`"; 
					}
				} catch {
					return "`elearning`.`escola`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENEscolaEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "nome", "Nome"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENEscolaEntityConfiguration.GetPhysicalTableName();
		}
	} // ENEscolaEntity

	/// <summary>
	/// Entity <code>ENEscolaEntityRecord</code> that represents the Service Studio entity
	///  <code>Escola</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Escola", "DQgfq9HUkEGJyIkF_KJY7g", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`escola`", null)]
	[Serializable()]
	public partial struct ENEscolaEntityRecord: ISerializable, ITypedRecord<ENEscolaEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*uSq8DJA4U0a0_Eu60OCzbw");
		internal static readonly GlobalObjectKey IdNome = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*H+kDBYsjSkWqZgSId6VvXw");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private long _ssId;
		public long ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(2, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Nome", 100, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Nome")]
		private string _ssNome;
		public string ssNome {
			get {
				return _ssNome;
			}
			set {
				if ((_ssNome!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssNome = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENEscolaEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0L;
			_ssNome = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadLongInteger(index++, "Escola.Id", 0L);
			ssNome = r.ReadText(index++, "Escola.Nome", "");
			ChangedAttributes = new BitArray(2, false);
			OptimizedAttributes = new BitArray(2, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENEscolaEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENEscolaEntityRecord a, ENEscolaEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssNome != b.ssNome) return false;
			return true;
		}

		public static bool operator != (ENEscolaEntityRecord a, ENEscolaEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENEscolaEntityRecord)) return false;
			return (this == (ENEscolaEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssNome.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENEscolaEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0L;
			_ssNome = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNome", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNome' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNome = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENEscolaEntityRecord Duplicate() {
			ENEscolaEntityRecord t;
			t._ssId = this._ssId;
			t._ssNome = this._ssNome;
			t.ChangedAttributes = new BitArray(2);
			t.OptimizedAttributes = new BitArray(2);
			for (int i = 0; i < 2; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Nome")) VarValue.AppendAttribute(recordElem, "Nome", ssNome, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Nome");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "nome") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Nome")) variable.Value = ssNome; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return ChangedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdNome)) {
				return OptimizedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdNome) {
				return ssNome;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(2);
			OptimizedAttributes = new BitArray(2);
			if (other == null) return;
			ssId = (long) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssNome = (string) other.AttributeGet(IdNome);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdNome);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdNome);
		}
		public bool IsDefault() {
			ENEscolaEntityRecord defaultStruct = new ENEscolaEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssNome != defaultStruct.ssNome) return false;
			return true;
		}
	} // ENEscolaEntityRecord

	public class ENVinculoEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "51066ec0-e9f6-4bfd-9611-4218fa112d69", "Vinculo", "`elearning`.`vinculo`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`vinculo`"; 
					}
				} catch {
					return "`elearning`.`vinculo`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENVinculoEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "descricao", "Descricao"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENVinculoEntityConfiguration.GetPhysicalTableName();
		}
	} // ENVinculoEntity

	/// <summary>
	/// Entity <code>ENVinculoEntityRecord</code> that represents the Service Studio entity
	///  <code>Vinculo</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Vinculo", "wG4GUfbp_UuWEUIY+hEtaQ", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`vinculo`", null)]
	[Serializable()]
	public partial struct ENVinculoEntityRecord: ISerializable, ITypedRecord<ENVinculoEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*Yfztv3qqWUypA_QN7KobvQ");
		internal static readonly GlobalObjectKey IdDescricao = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*cvOuUhL+FEi5JqScoL9wqA");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, false, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private int _ssId;
		public int ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(2, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Descricao", 15, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Descricao")]
		private string _ssDescricao;
		public string ssDescricao {
			get {
				return _ssDescricao;
			}
			set {
				if ((_ssDescricao!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssDescricao = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENVinculoEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0;
			_ssDescricao = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadInteger(index++, "Vinculo.Id", 0);
			ssDescricao = r.ReadText(index++, "Vinculo.Descricao", "");
			ChangedAttributes = new BitArray(2, false);
			OptimizedAttributes = new BitArray(2, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENVinculoEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENVinculoEntityRecord a, ENVinculoEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssDescricao != b.ssDescricao) return false;
			return true;
		}

		public static bool operator != (ENVinculoEntityRecord a, ENVinculoEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENVinculoEntityRecord)) return false;
			return (this == (ENVinculoEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssDescricao.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENVinculoEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0;
			_ssDescricao = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDescricao", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDescricao' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDescricao = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENVinculoEntityRecord Duplicate() {
			ENVinculoEntityRecord t;
			t._ssId = this._ssId;
			t._ssDescricao = this._ssDescricao;
			t.ChangedAttributes = new BitArray(2);
			t.OptimizedAttributes = new BitArray(2);
			for (int i = 0; i < 2; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Descricao")) VarValue.AppendAttribute(recordElem, "Descricao", ssDescricao, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Descricao");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "descricao") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Descricao")) variable.Value = ssDescricao; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdDescricao)) {
				return ChangedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdDescricao)) {
				return OptimizedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdDescricao) {
				return ssDescricao;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(2);
			OptimizedAttributes = new BitArray(2);
			if (other == null) return;
			ssId = (int) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssDescricao = (string) other.AttributeGet(IdDescricao);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdDescricao);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdDescricao);
		}
		public bool IsDefault() {
			ENVinculoEntityRecord defaultStruct = new ENVinculoEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssDescricao != defaultStruct.ssDescricao) return false;
			return true;
		}
	} // ENVinculoEntityRecord

	public class ENStatusDesafioEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "eed75aba-33a2-4c4e-9c22-212e9c332388", "6cd3e898-f9d0-4c00-9f39-3e6eab2cda9e", "StatusDesafio", "`elearning`.`status_desafio`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`elearning`.`status_desafio`"; 
					}
				} catch {
					return "`elearning`.`status_desafio`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENStatusDesafioEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "id", "Id"
			}
			, { "descricao", "Descricao"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENStatusDesafioEntityConfiguration.GetPhysicalTableName();
		}
	} // ENStatusDesafioEntity

	/// <summary>
	/// Entity <code>ENStatusDesafioEntityRecord</code> that represents the Service Studio entity
	///  <code>StatusDesafio</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("StatusDesafio", "mOjTbND5AEyfOT5uqyzang", "ulrX7qIzTkycIiEunDMjiA", 0, "`elearning`.`status_desafio`", null)]
	[Serializable()]
	public partial struct ENStatusDesafioEntityRecord: ISerializable, ITypedRecord<ENStatusDesafioEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdId = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*f+f53uK2D0GHZXcy+0N9uA");
		internal static readonly GlobalObjectKey IdDescricao = GlobalObjectKey.Parse("ulrX7qIzTkycIiEunDMjiA*5ebsM+YlW0u+BMurGXb0rA");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Id", 0, false, true, false, true)]
		[System.Xml.Serialization.XmlElement("Id")]
		private int _ssId;
		public int ssId {
			get {
				return _ssId;
			}
			set {
				if ((_ssId!=value) || OptimizedAttributes[0]) {
					ChangedAttributes = new BitArray(2, true);
					_ssId = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Descricao", 15, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Descricao")]
		private string _ssDescricao;
		public string ssDescricao {
			get {
				return _ssDescricao;
			}
			set {
				if ((_ssDescricao!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssDescricao = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENStatusDesafioEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0;
			_ssDescricao = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssId = r.ReadInteger(index++, "StatusDesafio.Id", 0);
			ssDescricao = r.ReadText(index++, "StatusDesafio.Descricao", "");
			ChangedAttributes = new BitArray(2, false);
			OptimizedAttributes = new BitArray(2, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENStatusDesafioEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENStatusDesafioEntityRecord a, ENStatusDesafioEntityRecord b) {
			if (a.ssId != b.ssId) return false;
			if (a.ssDescricao != b.ssDescricao) return false;
			return true;
		}

		public static bool operator != (ENStatusDesafioEntityRecord a, ENStatusDesafioEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENStatusDesafioEntityRecord)) return false;
			return (this == (ENStatusDesafioEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssId.GetHashCode()
				^ ssDescricao.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENStatusDesafioEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(2, true);
			OptimizedAttributes = new BitArray(2, false);
			_ssId = 0;
			_ssDescricao = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssId = (int) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDescricao", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDescricao' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDescricao = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENStatusDesafioEntityRecord Duplicate() {
			ENStatusDesafioEntityRecord t;
			t._ssId = this._ssId;
			t._ssDescricao = this._ssDescricao;
			t.ChangedAttributes = new BitArray(2);
			t.OptimizedAttributes = new BitArray(2);
			for (int i = 0; i < 2; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Id")) VarValue.AppendAttribute(recordElem, "Id", ssId, detailLevel, TypeKind.Integer); else VarValue.AppendOptimizedAttribute(recordElem, "Id");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Descricao")) VarValue.AppendAttribute(recordElem, "Descricao", ssDescricao, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Descricao");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "id") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Id")) variable.Value = ssId; else variable.Optimized = true;
			} else if (head == "descricao") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Descricao")) variable.Value = ssDescricao; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdDescricao)) {
				return ChangedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdId)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdDescricao)) {
				return OptimizedAttributes[1];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdId) {
				return ssId;
			} else if (key == IdDescricao) {
				return ssDescricao;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(2);
			OptimizedAttributes = new BitArray(2);
			if (other == null) return;
			ssId = (int) other.AttributeGet(IdId);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdId);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdId);
			ssDescricao = (string) other.AttributeGet(IdDescricao);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdDescricao);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdDescricao);
		}
		public bool IsDefault() {
			ENStatusDesafioEntityRecord defaultStruct = new ENStatusDesafioEntityRecord(null);
			if (this.ssId != defaultStruct.ssId) return false;
			if (this.ssDescricao != defaultStruct.ssDescricao) return false;
			return true;
		}
	} // ENStatusDesafioEntityRecord

} // OutSystems.NsseLearningDB
