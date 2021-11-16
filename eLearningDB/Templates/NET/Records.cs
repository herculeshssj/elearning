using System;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NsseLearningDB {

	/// <summary>
	/// Structure <code>RCPessoaAtributoRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPessoaAtributoRecord: ISerializable, ITypedRecord<RCPessoaAtributoRecord> {
		internal static readonly GlobalObjectKey IdPessoaAtributo = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*FLFeb+A6QR7t_mZpcSJbJg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("PessoaAtributo")]
		public ENPessoaAtributoEntityRecord ssENPessoaAtributo;


		public static implicit operator ENPessoaAtributoEntityRecord(RCPessoaAtributoRecord r) {
			return r.ssENPessoaAtributo;
		}

		public static implicit operator RCPessoaAtributoRecord(ENPessoaAtributoEntityRecord r) {
			RCPessoaAtributoRecord res = new RCPessoaAtributoRecord(null);
			res.ssENPessoaAtributo = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENPessoaAtributo.ChangedAttributes = value;
			}
			get {
				return ssENPessoaAtributo.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCPessoaAtributoRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENPessoaAtributo = new ENPessoaAtributoEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENPessoaAtributo.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENPessoaAtributo.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENPessoaAtributo.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENPessoaAtributo.Read(r, ref index);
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
		public void ReadIM(RCPessoaAtributoRecord r) {
			this = r;
		}


		public static bool operator == (RCPessoaAtributoRecord a, RCPessoaAtributoRecord b) {
			if (a.ssENPessoaAtributo != b.ssENPessoaAtributo) return false;
			return true;
		}

		public static bool operator != (RCPessoaAtributoRecord a, RCPessoaAtributoRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPessoaAtributoRecord)) return false;
			return (this == (RCPessoaAtributoRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENPessoaAtributo.GetHashCode()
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

		public RCPessoaAtributoRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENPessoaAtributo = new ENPessoaAtributoEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENPessoaAtributo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENPessoaAtributo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENPessoaAtributo = (ENPessoaAtributoEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENPessoaAtributo.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENPessoaAtributo.InternalRecursiveSave();
		}


		public RCPessoaAtributoRecord Duplicate() {
			RCPessoaAtributoRecord t;
			t.ssENPessoaAtributo = (ENPessoaAtributoEntityRecord) this.ssENPessoaAtributo.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENPessoaAtributo.ToXml(this, recordElem, "PessoaAtributo", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "pessoaatributo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaAtributo")) variable.Value = ssENPessoaAtributo; else variable.Optimized = true;
				variable.SetFieldName("pessoaatributo");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENPessoaAtributo.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENPessoaAtributo.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPessoaAtributo) {
				return ssENPessoaAtributo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENPessoaAtributo.FillFromOther((IRecord) other.AttributeGet(IdPessoaAtributo));
		}
		public bool IsDefault() {
			RCPessoaAtributoRecord defaultStruct = new RCPessoaAtributoRecord(null);
			if (this.ssENPessoaAtributo != defaultStruct.ssENPessoaAtributo) return false;
			return true;
		}
	} // RCPessoaAtributoRecord

	/// <summary>
	/// Structure <code>RCDesafioAtributoRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCDesafioAtributoRecord: ISerializable, ITypedRecord<RCDesafioAtributoRecord> {
		internal static readonly GlobalObjectKey IdDesafioAtributo = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*ZEJ1dTpZeQgeQwWfk_6zUw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("DesafioAtributo")]
		public ENDesafioAtributoEntityRecord ssENDesafioAtributo;


		public static implicit operator ENDesafioAtributoEntityRecord(RCDesafioAtributoRecord r) {
			return r.ssENDesafioAtributo;
		}

		public static implicit operator RCDesafioAtributoRecord(ENDesafioAtributoEntityRecord r) {
			RCDesafioAtributoRecord res = new RCDesafioAtributoRecord(null);
			res.ssENDesafioAtributo = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENDesafioAtributo.ChangedAttributes = value;
			}
			get {
				return ssENDesafioAtributo.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCDesafioAtributoRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENDesafioAtributo = new ENDesafioAtributoEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENDesafioAtributo.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENDesafioAtributo.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENDesafioAtributo.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENDesafioAtributo.Read(r, ref index);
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
		public void ReadIM(RCDesafioAtributoRecord r) {
			this = r;
		}


		public static bool operator == (RCDesafioAtributoRecord a, RCDesafioAtributoRecord b) {
			if (a.ssENDesafioAtributo != b.ssENDesafioAtributo) return false;
			return true;
		}

		public static bool operator != (RCDesafioAtributoRecord a, RCDesafioAtributoRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCDesafioAtributoRecord)) return false;
			return (this == (RCDesafioAtributoRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENDesafioAtributo.GetHashCode()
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

		public RCDesafioAtributoRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENDesafioAtributo = new ENDesafioAtributoEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENDesafioAtributo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENDesafioAtributo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENDesafioAtributo = (ENDesafioAtributoEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENDesafioAtributo.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENDesafioAtributo.InternalRecursiveSave();
		}


		public RCDesafioAtributoRecord Duplicate() {
			RCDesafioAtributoRecord t;
			t.ssENDesafioAtributo = (ENDesafioAtributoEntityRecord) this.ssENDesafioAtributo.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENDesafioAtributo.ToXml(this, recordElem, "DesafioAtributo", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "desafioatributo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DesafioAtributo")) variable.Value = ssENDesafioAtributo; else variable.Optimized = true;
				variable.SetFieldName("desafioatributo");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENDesafioAtributo.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENDesafioAtributo.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdDesafioAtributo) {
				return ssENDesafioAtributo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENDesafioAtributo.FillFromOther((IRecord) other.AttributeGet(IdDesafioAtributo));
		}
		public bool IsDefault() {
			RCDesafioAtributoRecord defaultStruct = new RCDesafioAtributoRecord(null);
			if (this.ssENDesafioAtributo != defaultStruct.ssENDesafioAtributo) return false;
			return true;
		}
	} // RCDesafioAtributoRecord

	/// <summary>
	/// Structure <code>RCDesafioRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCDesafioRecord: ISerializable, ITypedRecord<RCDesafioRecord> {
		internal static readonly GlobalObjectKey IdDesafio = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*yMVl6saBfnyt2n5tClCqvg");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Desafio")]
		public ENDesafioEntityRecord ssENDesafio;


		public static implicit operator ENDesafioEntityRecord(RCDesafioRecord r) {
			return r.ssENDesafio;
		}

		public static implicit operator RCDesafioRecord(ENDesafioEntityRecord r) {
			RCDesafioRecord res = new RCDesafioRecord(null);
			res.ssENDesafio = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENDesafio.ChangedAttributes = value;
			}
			get {
				return ssENDesafio.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCDesafioRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENDesafio = new ENDesafioEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(7, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENDesafio.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENDesafio.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENDesafio.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENDesafio.Read(r, ref index);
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
		public void ReadIM(RCDesafioRecord r) {
			this = r;
		}


		public static bool operator == (RCDesafioRecord a, RCDesafioRecord b) {
			if (a.ssENDesafio != b.ssENDesafio) return false;
			return true;
		}

		public static bool operator != (RCDesafioRecord a, RCDesafioRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCDesafioRecord)) return false;
			return (this == (RCDesafioRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENDesafio.GetHashCode()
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

		public RCDesafioRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENDesafio = new ENDesafioEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENDesafio", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENDesafio' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENDesafio = (ENDesafioEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENDesafio.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENDesafio.InternalRecursiveSave();
		}


		public RCDesafioRecord Duplicate() {
			RCDesafioRecord t;
			t.ssENDesafio = (ENDesafioEntityRecord) this.ssENDesafio.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENDesafio.ToXml(this, recordElem, "Desafio", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "desafio") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Desafio")) variable.Value = ssENDesafio; else variable.Optimized = true;
				variable.SetFieldName("desafio");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENDesafio.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENDesafio.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdDesafio) {
				return ssENDesafio;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENDesafio.FillFromOther((IRecord) other.AttributeGet(IdDesafio));
		}
		public bool IsDefault() {
			RCDesafioRecord defaultStruct = new RCDesafioRecord(null);
			if (this.ssENDesafio != defaultStruct.ssENDesafio) return false;
			return true;
		}
	} // RCDesafioRecord

	/// <summary>
	/// Structure <code>RCPessoaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPessoaRecord: ISerializable, ITypedRecord<RCPessoaRecord> {
		internal static readonly GlobalObjectKey IdPessoa = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*lDLvvmWnQu4mWL5YgDntKw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Pessoa")]
		public ENPessoaEntityRecord ssENPessoa;


		public static implicit operator ENPessoaEntityRecord(RCPessoaRecord r) {
			return r.ssENPessoa;
		}

		public static implicit operator RCPessoaRecord(ENPessoaEntityRecord r) {
			RCPessoaRecord res = new RCPessoaRecord(null);
			res.ssENPessoa = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENPessoa.ChangedAttributes = value;
			}
			get {
				return ssENPessoa.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCPessoaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENPessoa = new ENPessoaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(7, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENPessoa.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENPessoa.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENPessoa.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENPessoa.Read(r, ref index);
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
		public void ReadIM(RCPessoaRecord r) {
			this = r;
		}


		public static bool operator == (RCPessoaRecord a, RCPessoaRecord b) {
			if (a.ssENPessoa != b.ssENPessoa) return false;
			return true;
		}

		public static bool operator != (RCPessoaRecord a, RCPessoaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPessoaRecord)) return false;
			return (this == (RCPessoaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENPessoa.GetHashCode()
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

		public RCPessoaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENPessoa = new ENPessoaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENPessoa", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENPessoa' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENPessoa = (ENPessoaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENPessoa.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENPessoa.InternalRecursiveSave();
		}


		public RCPessoaRecord Duplicate() {
			RCPessoaRecord t;
			t.ssENPessoa = (ENPessoaEntityRecord) this.ssENPessoa.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENPessoa.ToXml(this, recordElem, "Pessoa", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "pessoa") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Pessoa")) variable.Value = ssENPessoa; else variable.Optimized = true;
				variable.SetFieldName("pessoa");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENPessoa.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENPessoa.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPessoa) {
				return ssENPessoa;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENPessoa.FillFromOther((IRecord) other.AttributeGet(IdPessoa));
		}
		public bool IsDefault() {
			RCPessoaRecord defaultStruct = new RCPessoaRecord(null);
			if (this.ssENPessoa != defaultStruct.ssENPessoa) return false;
			return true;
		}
	} // RCPessoaRecord

	/// <summary>
	/// Structure <code>RCCarrinhoRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCCarrinhoRecord: ISerializable, ITypedRecord<RCCarrinhoRecord> {
		internal static readonly GlobalObjectKey IdCarrinho = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*yJp4q3gxNCGY1oZGus4a4Q");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Carrinho")]
		public ENCarrinhoEntityRecord ssENCarrinho;


		public static implicit operator ENCarrinhoEntityRecord(RCCarrinhoRecord r) {
			return r.ssENCarrinho;
		}

		public static implicit operator RCCarrinhoRecord(ENCarrinhoEntityRecord r) {
			RCCarrinhoRecord res = new RCCarrinhoRecord(null);
			res.ssENCarrinho = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENCarrinho.ChangedAttributes = value;
			}
			get {
				return ssENCarrinho.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCCarrinhoRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENCarrinho = new ENCarrinhoEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENCarrinho.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENCarrinho.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENCarrinho.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENCarrinho.Read(r, ref index);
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
		public void ReadIM(RCCarrinhoRecord r) {
			this = r;
		}


		public static bool operator == (RCCarrinhoRecord a, RCCarrinhoRecord b) {
			if (a.ssENCarrinho != b.ssENCarrinho) return false;
			return true;
		}

		public static bool operator != (RCCarrinhoRecord a, RCCarrinhoRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCCarrinhoRecord)) return false;
			return (this == (RCCarrinhoRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENCarrinho.GetHashCode()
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

		public RCCarrinhoRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENCarrinho = new ENCarrinhoEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENCarrinho", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENCarrinho' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENCarrinho = (ENCarrinhoEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENCarrinho.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENCarrinho.InternalRecursiveSave();
		}


		public RCCarrinhoRecord Duplicate() {
			RCCarrinhoRecord t;
			t.ssENCarrinho = (ENCarrinhoEntityRecord) this.ssENCarrinho.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENCarrinho.ToXml(this, recordElem, "Carrinho", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "carrinho") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Carrinho")) variable.Value = ssENCarrinho; else variable.Optimized = true;
				variable.SetFieldName("carrinho");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENCarrinho.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENCarrinho.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdCarrinho) {
				return ssENCarrinho;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENCarrinho.FillFromOther((IRecord) other.AttributeGet(IdCarrinho));
		}
		public bool IsDefault() {
			RCCarrinhoRecord defaultStruct = new RCCarrinhoRecord(null);
			if (this.ssENCarrinho != defaultStruct.ssENCarrinho) return false;
			return true;
		}
	} // RCCarrinhoRecord

	/// <summary>
	/// Structure <code>RCDisciplinaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCDisciplinaRecord: ISerializable, ITypedRecord<RCDisciplinaRecord> {
		internal static readonly GlobalObjectKey IdDisciplina = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*_bcECjH9W+jOpbqp09GG_A");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Disciplina")]
		public ENDisciplinaEntityRecord ssENDisciplina;


		public static implicit operator ENDisciplinaEntityRecord(RCDisciplinaRecord r) {
			return r.ssENDisciplina;
		}

		public static implicit operator RCDisciplinaRecord(ENDisciplinaEntityRecord r) {
			RCDisciplinaRecord res = new RCDisciplinaRecord(null);
			res.ssENDisciplina = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENDisciplina.ChangedAttributes = value;
			}
			get {
				return ssENDisciplina.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCDisciplinaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENDisciplina = new ENDisciplinaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(3, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENDisciplina.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENDisciplina.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENDisciplina.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENDisciplina.Read(r, ref index);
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
		public void ReadIM(RCDisciplinaRecord r) {
			this = r;
		}


		public static bool operator == (RCDisciplinaRecord a, RCDisciplinaRecord b) {
			if (a.ssENDisciplina != b.ssENDisciplina) return false;
			return true;
		}

		public static bool operator != (RCDisciplinaRecord a, RCDisciplinaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCDisciplinaRecord)) return false;
			return (this == (RCDisciplinaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENDisciplina.GetHashCode()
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

		public RCDisciplinaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENDisciplina = new ENDisciplinaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENDisciplina", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENDisciplina' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENDisciplina = (ENDisciplinaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENDisciplina.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENDisciplina.InternalRecursiveSave();
		}


		public RCDisciplinaRecord Duplicate() {
			RCDisciplinaRecord t;
			t.ssENDisciplina = (ENDisciplinaEntityRecord) this.ssENDisciplina.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENDisciplina.ToXml(this, recordElem, "Disciplina", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "disciplina") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Disciplina")) variable.Value = ssENDisciplina; else variable.Optimized = true;
				variable.SetFieldName("disciplina");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENDisciplina.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENDisciplina.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdDisciplina) {
				return ssENDisciplina;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENDisciplina.FillFromOther((IRecord) other.AttributeGet(IdDisciplina));
		}
		public bool IsDefault() {
			RCDisciplinaRecord defaultStruct = new RCDisciplinaRecord(null);
			if (this.ssENDisciplina != defaultStruct.ssENDisciplina) return false;
			return true;
		}
	} // RCDisciplinaRecord

	/// <summary>
	/// Structure <code>RCPessoaDesafioRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPessoaDesafioRecord: ISerializable, ITypedRecord<RCPessoaDesafioRecord> {
		internal static readonly GlobalObjectKey IdPessoaDesafio = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*R44M0NPuSvXVu112lPs9rw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("PessoaDesafio")]
		public ENPessoaDesafioEntityRecord ssENPessoaDesafio;


		public static implicit operator ENPessoaDesafioEntityRecord(RCPessoaDesafioRecord r) {
			return r.ssENPessoaDesafio;
		}

		public static implicit operator RCPessoaDesafioRecord(ENPessoaDesafioEntityRecord r) {
			RCPessoaDesafioRecord res = new RCPessoaDesafioRecord(null);
			res.ssENPessoaDesafio = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENPessoaDesafio.ChangedAttributes = value;
			}
			get {
				return ssENPessoaDesafio.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCPessoaDesafioRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENPessoaDesafio = new ENPessoaDesafioEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENPessoaDesafio.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENPessoaDesafio.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENPessoaDesafio.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENPessoaDesafio.Read(r, ref index);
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
		public void ReadIM(RCPessoaDesafioRecord r) {
			this = r;
		}


		public static bool operator == (RCPessoaDesafioRecord a, RCPessoaDesafioRecord b) {
			if (a.ssENPessoaDesafio != b.ssENPessoaDesafio) return false;
			return true;
		}

		public static bool operator != (RCPessoaDesafioRecord a, RCPessoaDesafioRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPessoaDesafioRecord)) return false;
			return (this == (RCPessoaDesafioRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENPessoaDesafio.GetHashCode()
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

		public RCPessoaDesafioRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENPessoaDesafio = new ENPessoaDesafioEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENPessoaDesafio", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENPessoaDesafio' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENPessoaDesafio = (ENPessoaDesafioEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENPessoaDesafio.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENPessoaDesafio.InternalRecursiveSave();
		}


		public RCPessoaDesafioRecord Duplicate() {
			RCPessoaDesafioRecord t;
			t.ssENPessoaDesafio = (ENPessoaDesafioEntityRecord) this.ssENPessoaDesafio.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENPessoaDesafio.ToXml(this, recordElem, "PessoaDesafio", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "pessoadesafio") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PessoaDesafio")) variable.Value = ssENPessoaDesafio; else variable.Optimized = true;
				variable.SetFieldName("pessoadesafio");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENPessoaDesafio.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENPessoaDesafio.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPessoaDesafio) {
				return ssENPessoaDesafio;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENPessoaDesafio.FillFromOther((IRecord) other.AttributeGet(IdPessoaDesafio));
		}
		public bool IsDefault() {
			RCPessoaDesafioRecord defaultStruct = new RCPessoaDesafioRecord(null);
			if (this.ssENPessoaDesafio != defaultStruct.ssENPessoaDesafio) return false;
			return true;
		}
	} // RCPessoaDesafioRecord

	/// <summary>
	/// Structure <code>RCAtributoRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAtributoRecord: ISerializable, ITypedRecord<RCAtributoRecord> {
		internal static readonly GlobalObjectKey IdAtributo = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*kDA3fCjg_5b6+EMagOpPOQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Atributo")]
		public ENAtributoEntityRecord ssENAtributo;


		public static implicit operator ENAtributoEntityRecord(RCAtributoRecord r) {
			return r.ssENAtributo;
		}

		public static implicit operator RCAtributoRecord(ENAtributoEntityRecord r) {
			RCAtributoRecord res = new RCAtributoRecord(null);
			res.ssENAtributo = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENAtributo.ChangedAttributes = value;
			}
			get {
				return ssENAtributo.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCAtributoRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENAtributo = new ENAtributoEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(2, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENAtributo.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENAtributo.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENAtributo.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENAtributo.Read(r, ref index);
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
		public void ReadIM(RCAtributoRecord r) {
			this = r;
		}


		public static bool operator == (RCAtributoRecord a, RCAtributoRecord b) {
			if (a.ssENAtributo != b.ssENAtributo) return false;
			return true;
		}

		public static bool operator != (RCAtributoRecord a, RCAtributoRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAtributoRecord)) return false;
			return (this == (RCAtributoRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENAtributo.GetHashCode()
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

		public RCAtributoRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENAtributo = new ENAtributoEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENAtributo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENAtributo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENAtributo = (ENAtributoEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENAtributo.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENAtributo.InternalRecursiveSave();
		}


		public RCAtributoRecord Duplicate() {
			RCAtributoRecord t;
			t.ssENAtributo = (ENAtributoEntityRecord) this.ssENAtributo.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENAtributo.ToXml(this, recordElem, "Atributo", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "atributo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Atributo")) variable.Value = ssENAtributo; else variable.Optimized = true;
				variable.SetFieldName("atributo");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENAtributo.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENAtributo.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAtributo) {
				return ssENAtributo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENAtributo.FillFromOther((IRecord) other.AttributeGet(IdAtributo));
		}
		public bool IsDefault() {
			RCAtributoRecord defaultStruct = new RCAtributoRecord(null);
			if (this.ssENAtributo != defaultStruct.ssENAtributo) return false;
			return true;
		}
	} // RCAtributoRecord

	/// <summary>
	/// Structure <code>RCTurmaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCTurmaRecord: ISerializable, ITypedRecord<RCTurmaRecord> {
		internal static readonly GlobalObjectKey IdTurma = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*0aYuF422U7qWL0aHcPHpKQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Turma")]
		public ENTurmaEntityRecord ssENTurma;


		public static implicit operator ENTurmaEntityRecord(RCTurmaRecord r) {
			return r.ssENTurma;
		}

		public static implicit operator RCTurmaRecord(ENTurmaEntityRecord r) {
			RCTurmaRecord res = new RCTurmaRecord(null);
			res.ssENTurma = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENTurma.ChangedAttributes = value;
			}
			get {
				return ssENTurma.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCTurmaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENTurma = new ENTurmaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENTurma.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENTurma.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENTurma.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENTurma.Read(r, ref index);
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
		public void ReadIM(RCTurmaRecord r) {
			this = r;
		}


		public static bool operator == (RCTurmaRecord a, RCTurmaRecord b) {
			if (a.ssENTurma != b.ssENTurma) return false;
			return true;
		}

		public static bool operator != (RCTurmaRecord a, RCTurmaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCTurmaRecord)) return false;
			return (this == (RCTurmaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENTurma.GetHashCode()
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

		public RCTurmaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENTurma = new ENTurmaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENTurma", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENTurma' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENTurma = (ENTurmaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENTurma.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENTurma.InternalRecursiveSave();
		}


		public RCTurmaRecord Duplicate() {
			RCTurmaRecord t;
			t.ssENTurma = (ENTurmaEntityRecord) this.ssENTurma.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENTurma.ToXml(this, recordElem, "Turma", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "turma") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Turma")) variable.Value = ssENTurma; else variable.Optimized = true;
				variable.SetFieldName("turma");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENTurma.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENTurma.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdTurma) {
				return ssENTurma;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENTurma.FillFromOther((IRecord) other.AttributeGet(IdTurma));
		}
		public bool IsDefault() {
			RCTurmaRecord defaultStruct = new RCTurmaRecord(null);
			if (this.ssENTurma != defaultStruct.ssENTurma) return false;
			return true;
		}
	} // RCTurmaRecord

	/// <summary>
	/// Structure <code>RCConquistaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCConquistaRecord: ISerializable, ITypedRecord<RCConquistaRecord> {
		internal static readonly GlobalObjectKey IdConquista = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*0FwlArqa6EksAEMXKCM1Og");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Conquista")]
		public ENConquistaEntityRecord ssENConquista;


		public static implicit operator ENConquistaEntityRecord(RCConquistaRecord r) {
			return r.ssENConquista;
		}

		public static implicit operator RCConquistaRecord(ENConquistaEntityRecord r) {
			RCConquistaRecord res = new RCConquistaRecord(null);
			res.ssENConquista = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENConquista.ChangedAttributes = value;
			}
			get {
				return ssENConquista.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCConquistaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENConquista = new ENConquistaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(4, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENConquista.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENConquista.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENConquista.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENConquista.Read(r, ref index);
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
		public void ReadIM(RCConquistaRecord r) {
			this = r;
		}


		public static bool operator == (RCConquistaRecord a, RCConquistaRecord b) {
			if (a.ssENConquista != b.ssENConquista) return false;
			return true;
		}

		public static bool operator != (RCConquistaRecord a, RCConquistaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCConquistaRecord)) return false;
			return (this == (RCConquistaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENConquista.GetHashCode()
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

		public RCConquistaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENConquista = new ENConquistaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENConquista", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENConquista' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENConquista = (ENConquistaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENConquista.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENConquista.InternalRecursiveSave();
		}


		public RCConquistaRecord Duplicate() {
			RCConquistaRecord t;
			t.ssENConquista = (ENConquistaEntityRecord) this.ssENConquista.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENConquista.ToXml(this, recordElem, "Conquista", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "conquista") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Conquista")) variable.Value = ssENConquista; else variable.Optimized = true;
				variable.SetFieldName("conquista");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENConquista.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENConquista.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdConquista) {
				return ssENConquista;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENConquista.FillFromOther((IRecord) other.AttributeGet(IdConquista));
		}
		public bool IsDefault() {
			RCConquistaRecord defaultStruct = new RCConquistaRecord(null);
			if (this.ssENConquista != defaultStruct.ssENConquista) return false;
			return true;
		}
	} // RCConquistaRecord

	/// <summary>
	/// Structure <code>RCHistoricoCompraRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCHistoricoCompraRecord: ISerializable, ITypedRecord<RCHistoricoCompraRecord> {
		internal static readonly GlobalObjectKey IdHistoricoCompra = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*WJez5qw4oT4AcJg4nBbI4A");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("HistoricoCompra")]
		public ENHistoricoCompraEntityRecord ssENHistoricoCompra;


		public static implicit operator ENHistoricoCompraEntityRecord(RCHistoricoCompraRecord r) {
			return r.ssENHistoricoCompra;
		}

		public static implicit operator RCHistoricoCompraRecord(ENHistoricoCompraEntityRecord r) {
			RCHistoricoCompraRecord res = new RCHistoricoCompraRecord(null);
			res.ssENHistoricoCompra = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENHistoricoCompra.ChangedAttributes = value;
			}
			get {
				return ssENHistoricoCompra.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCHistoricoCompraRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENHistoricoCompra = new ENHistoricoCompraEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(6, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENHistoricoCompra.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENHistoricoCompra.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENHistoricoCompra.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENHistoricoCompra.Read(r, ref index);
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
		public void ReadIM(RCHistoricoCompraRecord r) {
			this = r;
		}


		public static bool operator == (RCHistoricoCompraRecord a, RCHistoricoCompraRecord b) {
			if (a.ssENHistoricoCompra != b.ssENHistoricoCompra) return false;
			return true;
		}

		public static bool operator != (RCHistoricoCompraRecord a, RCHistoricoCompraRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCHistoricoCompraRecord)) return false;
			return (this == (RCHistoricoCompraRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENHistoricoCompra.GetHashCode()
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

		public RCHistoricoCompraRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENHistoricoCompra = new ENHistoricoCompraEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENHistoricoCompra", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENHistoricoCompra' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENHistoricoCompra = (ENHistoricoCompraEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENHistoricoCompra.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENHistoricoCompra.InternalRecursiveSave();
		}


		public RCHistoricoCompraRecord Duplicate() {
			RCHistoricoCompraRecord t;
			t.ssENHistoricoCompra = (ENHistoricoCompraEntityRecord) this.ssENHistoricoCompra.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENHistoricoCompra.ToXml(this, recordElem, "HistoricoCompra", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "historicocompra") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".HistoricoCompra")) variable.Value = ssENHistoricoCompra; else variable.Optimized = true;
				variable.SetFieldName("historicocompra");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENHistoricoCompra.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENHistoricoCompra.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdHistoricoCompra) {
				return ssENHistoricoCompra;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENHistoricoCompra.FillFromOther((IRecord) other.AttributeGet(IdHistoricoCompra));
		}
		public bool IsDefault() {
			RCHistoricoCompraRecord defaultStruct = new RCHistoricoCompraRecord(null);
			if (this.ssENHistoricoCompra != defaultStruct.ssENHistoricoCompra) return false;
			return true;
		}
	} // RCHistoricoCompraRecord

	/// <summary>
	/// Structure <code>RCAlunoTurmaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAlunoTurmaRecord: ISerializable, ITypedRecord<RCAlunoTurmaRecord> {
		internal static readonly GlobalObjectKey IdAlunoTurma = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*6n8_8g2BXwbcuMR1m5i3qw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("AlunoTurma")]
		public ENAlunoTurmaEntityRecord ssENAlunoTurma;


		public static implicit operator ENAlunoTurmaEntityRecord(RCAlunoTurmaRecord r) {
			return r.ssENAlunoTurma;
		}

		public static implicit operator RCAlunoTurmaRecord(ENAlunoTurmaEntityRecord r) {
			RCAlunoTurmaRecord res = new RCAlunoTurmaRecord(null);
			res.ssENAlunoTurma = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENAlunoTurma.ChangedAttributes = value;
			}
			get {
				return ssENAlunoTurma.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCAlunoTurmaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENAlunoTurma = new ENAlunoTurmaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(3, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENAlunoTurma.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENAlunoTurma.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENAlunoTurma.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENAlunoTurma.Read(r, ref index);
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
		public void ReadIM(RCAlunoTurmaRecord r) {
			this = r;
		}


		public static bool operator == (RCAlunoTurmaRecord a, RCAlunoTurmaRecord b) {
			if (a.ssENAlunoTurma != b.ssENAlunoTurma) return false;
			return true;
		}

		public static bool operator != (RCAlunoTurmaRecord a, RCAlunoTurmaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAlunoTurmaRecord)) return false;
			return (this == (RCAlunoTurmaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENAlunoTurma.GetHashCode()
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

		public RCAlunoTurmaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENAlunoTurma = new ENAlunoTurmaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENAlunoTurma", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENAlunoTurma' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENAlunoTurma = (ENAlunoTurmaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENAlunoTurma.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENAlunoTurma.InternalRecursiveSave();
		}


		public RCAlunoTurmaRecord Duplicate() {
			RCAlunoTurmaRecord t;
			t.ssENAlunoTurma = (ENAlunoTurmaEntityRecord) this.ssENAlunoTurma.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENAlunoTurma.ToXml(this, recordElem, "AlunoTurma", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "alunoturma") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".AlunoTurma")) variable.Value = ssENAlunoTurma; else variable.Optimized = true;
				variable.SetFieldName("alunoturma");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENAlunoTurma.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENAlunoTurma.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAlunoTurma) {
				return ssENAlunoTurma;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENAlunoTurma.FillFromOther((IRecord) other.AttributeGet(IdAlunoTurma));
		}
		public bool IsDefault() {
			RCAlunoTurmaRecord defaultStruct = new RCAlunoTurmaRecord(null);
			if (this.ssENAlunoTurma != defaultStruct.ssENAlunoTurma) return false;
			return true;
		}
	} // RCAlunoTurmaRecord

	/// <summary>
	/// Structure <code>RCEscolaRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCEscolaRecord: ISerializable, ITypedRecord<RCEscolaRecord> {
		internal static readonly GlobalObjectKey IdEscola = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*41BYQXKGJ8yJgXzokZ6UXQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Escola")]
		public ENEscolaEntityRecord ssENEscola;


		public static implicit operator ENEscolaEntityRecord(RCEscolaRecord r) {
			return r.ssENEscola;
		}

		public static implicit operator RCEscolaRecord(ENEscolaEntityRecord r) {
			RCEscolaRecord res = new RCEscolaRecord(null);
			res.ssENEscola = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENEscola.ChangedAttributes = value;
			}
			get {
				return ssENEscola.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCEscolaRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENEscola = new ENEscolaEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(2, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENEscola.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENEscola.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENEscola.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENEscola.Read(r, ref index);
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
		public void ReadIM(RCEscolaRecord r) {
			this = r;
		}


		public static bool operator == (RCEscolaRecord a, RCEscolaRecord b) {
			if (a.ssENEscola != b.ssENEscola) return false;
			return true;
		}

		public static bool operator != (RCEscolaRecord a, RCEscolaRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCEscolaRecord)) return false;
			return (this == (RCEscolaRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENEscola.GetHashCode()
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

		public RCEscolaRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENEscola = new ENEscolaEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENEscola", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENEscola' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENEscola = (ENEscolaEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENEscola.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENEscola.InternalRecursiveSave();
		}


		public RCEscolaRecord Duplicate() {
			RCEscolaRecord t;
			t.ssENEscola = (ENEscolaEntityRecord) this.ssENEscola.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENEscola.ToXml(this, recordElem, "Escola", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "escola") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Escola")) variable.Value = ssENEscola; else variable.Optimized = true;
				variable.SetFieldName("escola");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENEscola.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENEscola.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdEscola) {
				return ssENEscola;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENEscola.FillFromOther((IRecord) other.AttributeGet(IdEscola));
		}
		public bool IsDefault() {
			RCEscolaRecord defaultStruct = new RCEscolaRecord(null);
			if (this.ssENEscola != defaultStruct.ssENEscola) return false;
			return true;
		}
	} // RCEscolaRecord

	/// <summary>
	/// Structure <code>RCVinculoRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCVinculoRecord: ISerializable, ITypedRecord<RCVinculoRecord> {
		internal static readonly GlobalObjectKey IdVinculo = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*HXvL9H5e7EnErujq2jKSkA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Vinculo")]
		public ENVinculoEntityRecord ssENVinculo;


		public static implicit operator ENVinculoEntityRecord(RCVinculoRecord r) {
			return r.ssENVinculo;
		}

		public static implicit operator RCVinculoRecord(ENVinculoEntityRecord r) {
			RCVinculoRecord res = new RCVinculoRecord(null);
			res.ssENVinculo = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENVinculo.ChangedAttributes = value;
			}
			get {
				return ssENVinculo.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCVinculoRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENVinculo = new ENVinculoEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(2, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENVinculo.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENVinculo.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENVinculo.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENVinculo.Read(r, ref index);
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
		public void ReadIM(RCVinculoRecord r) {
			this = r;
		}


		public static bool operator == (RCVinculoRecord a, RCVinculoRecord b) {
			if (a.ssENVinculo != b.ssENVinculo) return false;
			return true;
		}

		public static bool operator != (RCVinculoRecord a, RCVinculoRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCVinculoRecord)) return false;
			return (this == (RCVinculoRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENVinculo.GetHashCode()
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

		public RCVinculoRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENVinculo = new ENVinculoEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENVinculo", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENVinculo' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENVinculo = (ENVinculoEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENVinculo.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENVinculo.InternalRecursiveSave();
		}


		public RCVinculoRecord Duplicate() {
			RCVinculoRecord t;
			t.ssENVinculo = (ENVinculoEntityRecord) this.ssENVinculo.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENVinculo.ToXml(this, recordElem, "Vinculo", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "vinculo") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Vinculo")) variable.Value = ssENVinculo; else variable.Optimized = true;
				variable.SetFieldName("vinculo");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENVinculo.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENVinculo.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdVinculo) {
				return ssENVinculo;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENVinculo.FillFromOther((IRecord) other.AttributeGet(IdVinculo));
		}
		public bool IsDefault() {
			RCVinculoRecord defaultStruct = new RCVinculoRecord(null);
			if (this.ssENVinculo != defaultStruct.ssENVinculo) return false;
			return true;
		}
	} // RCVinculoRecord

	/// <summary>
	/// Structure <code>RCStatusDesafioRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCStatusDesafioRecord: ISerializable, ITypedRecord<RCStatusDesafioRecord> {
		internal static readonly GlobalObjectKey IdStatusDesafio = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*eeg65IskR2rcP7A0PU2BMw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("StatusDesafio")]
		public ENStatusDesafioEntityRecord ssENStatusDesafio;


		public static implicit operator ENStatusDesafioEntityRecord(RCStatusDesafioRecord r) {
			return r.ssENStatusDesafio;
		}

		public static implicit operator RCStatusDesafioRecord(ENStatusDesafioEntityRecord r) {
			RCStatusDesafioRecord res = new RCStatusDesafioRecord(null);
			res.ssENStatusDesafio = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENStatusDesafio.ChangedAttributes = value;
			}
			get {
				return ssENStatusDesafio.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCStatusDesafioRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENStatusDesafio = new ENStatusDesafioEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(2, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENStatusDesafio.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENStatusDesafio.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENStatusDesafio.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENStatusDesafio.Read(r, ref index);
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
		public void ReadIM(RCStatusDesafioRecord r) {
			this = r;
		}


		public static bool operator == (RCStatusDesafioRecord a, RCStatusDesafioRecord b) {
			if (a.ssENStatusDesafio != b.ssENStatusDesafio) return false;
			return true;
		}

		public static bool operator != (RCStatusDesafioRecord a, RCStatusDesafioRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCStatusDesafioRecord)) return false;
			return (this == (RCStatusDesafioRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENStatusDesafio.GetHashCode()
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

		public RCStatusDesafioRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENStatusDesafio = new ENStatusDesafioEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENStatusDesafio", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENStatusDesafio' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENStatusDesafio = (ENStatusDesafioEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENStatusDesafio.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENStatusDesafio.InternalRecursiveSave();
		}


		public RCStatusDesafioRecord Duplicate() {
			RCStatusDesafioRecord t;
			t.ssENStatusDesafio = (ENStatusDesafioEntityRecord) this.ssENStatusDesafio.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENStatusDesafio.ToXml(this, recordElem, "StatusDesafio", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "statusdesafio") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".StatusDesafio")) variable.Value = ssENStatusDesafio; else variable.Optimized = true;
				variable.SetFieldName("statusdesafio");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENStatusDesafio.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENStatusDesafio.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdStatusDesafio) {
				return ssENStatusDesafio;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENStatusDesafio.FillFromOther((IRecord) other.AttributeGet(IdStatusDesafio));
		}
		public bool IsDefault() {
			RCStatusDesafioRecord defaultStruct = new RCStatusDesafioRecord(null);
			if (this.ssENStatusDesafio != defaultStruct.ssENStatusDesafio) return false;
			return true;
		}
	} // RCStatusDesafioRecord
}
