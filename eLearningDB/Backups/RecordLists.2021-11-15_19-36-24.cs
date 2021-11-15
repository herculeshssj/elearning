using System;
using System.Data;
using System.Collections;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;
using OutSystems.HubEdition.RuntimePlatform.NewRuntime;

namespace OutSystems.NsseLearningDB {

	/// <summary>
	/// RecordList type <code>RLPessoaAtributoRecordList</code> that represents a record list of
	///  <code>PessoaAtributo</code>
	/// </summary>
	[Serializable()]
	public partial class RLPessoaAtributoRecordList: GenericRecordList<RCPessoaAtributoRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPessoaAtributoRecord GetElementDefaultValue() {
			return new RCPessoaAtributoRecord("");
		}

		public T[] ToArray<T>(Func<RCPessoaAtributoRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPessoaAtributoRecordList recordlist, Func<RCPessoaAtributoRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPessoaAtributoRecordList(RCPessoaAtributoRecord[] array) {
			RLPessoaAtributoRecordList result = new RLPessoaAtributoRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPessoaAtributoRecordList ToList<T>(T[] array, Func <T, RCPessoaAtributoRecord> converter) {
			RLPessoaAtributoRecordList result = new RLPessoaAtributoRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPessoaAtributoRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPessoaAtributoRecord> converter) {
			RLPessoaAtributoRecordList result = new RLPessoaAtributoRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPessoaAtributoRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaAtributoRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaAtributoRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPessoaAtributoRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPessoaAtributoRecord> NewList() {
			return new RLPessoaAtributoRecordList();
		}


	} // RLPessoaAtributoRecordList

	/// <summary>
	/// RecordList type <code>RLDesafioAtributoRecordList</code> that represents a record list of
	///  <code>DesafioAtributo</code>
	/// </summary>
	[Serializable()]
	public partial class RLDesafioAtributoRecordList: GenericRecordList<RCDesafioAtributoRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCDesafioAtributoRecord GetElementDefaultValue() {
			return new RCDesafioAtributoRecord("");
		}

		public T[] ToArray<T>(Func<RCDesafioAtributoRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLDesafioAtributoRecordList recordlist, Func<RCDesafioAtributoRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLDesafioAtributoRecordList(RCDesafioAtributoRecord[] array) {
			RLDesafioAtributoRecordList result = new RLDesafioAtributoRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLDesafioAtributoRecordList ToList<T>(T[] array, Func <T, RCDesafioAtributoRecord> converter) {
			RLDesafioAtributoRecordList result = new RLDesafioAtributoRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLDesafioAtributoRecordList FromRestList<T>(RestList<T> restList, Func <T, RCDesafioAtributoRecord> converter) {
			RLDesafioAtributoRecordList result = new RLDesafioAtributoRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLDesafioAtributoRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDesafioAtributoRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDesafioAtributoRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLDesafioAtributoRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCDesafioAtributoRecord> NewList() {
			return new RLDesafioAtributoRecordList();
		}


	} // RLDesafioAtributoRecordList

	/// <summary>
	/// RecordList type <code>RLDesafioRecordList</code> that represents a record list of
	///  <code>Desafio</code>
	/// </summary>
	[Serializable()]
	public partial class RLDesafioRecordList: GenericRecordList<RCDesafioRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCDesafioRecord GetElementDefaultValue() {
			return new RCDesafioRecord("");
		}

		public T[] ToArray<T>(Func<RCDesafioRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLDesafioRecordList recordlist, Func<RCDesafioRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLDesafioRecordList(RCDesafioRecord[] array) {
			RLDesafioRecordList result = new RLDesafioRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLDesafioRecordList ToList<T>(T[] array, Func <T, RCDesafioRecord> converter) {
			RLDesafioRecordList result = new RLDesafioRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLDesafioRecordList FromRestList<T>(RestList<T> restList, Func <T, RCDesafioRecord> converter) {
			RLDesafioRecordList result = new RLDesafioRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLDesafioRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDesafioRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDesafioRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLDesafioRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(7, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCDesafioRecord> NewList() {
			return new RLDesafioRecordList();
		}


	} // RLDesafioRecordList

	/// <summary>
	/// RecordList type <code>RLPessoaRecordList</code> that represents a record list of
	///  <code>Pessoa</code>
	/// </summary>
	[Serializable()]
	public partial class RLPessoaRecordList: GenericRecordList<RCPessoaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPessoaRecord GetElementDefaultValue() {
			return new RCPessoaRecord("");
		}

		public T[] ToArray<T>(Func<RCPessoaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPessoaRecordList recordlist, Func<RCPessoaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPessoaRecordList(RCPessoaRecord[] array) {
			RLPessoaRecordList result = new RLPessoaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPessoaRecordList ToList<T>(T[] array, Func <T, RCPessoaRecord> converter) {
			RLPessoaRecordList result = new RLPessoaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPessoaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPessoaRecord> converter) {
			RLPessoaRecordList result = new RLPessoaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPessoaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPessoaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(7, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPessoaRecord> NewList() {
			return new RLPessoaRecordList();
		}


	} // RLPessoaRecordList

	/// <summary>
	/// RecordList type <code>RLCarrinhoRecordList</code> that represents a record list of
	///  <code>Carrinho</code>
	/// </summary>
	[Serializable()]
	public partial class RLCarrinhoRecordList: GenericRecordList<RCCarrinhoRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCCarrinhoRecord GetElementDefaultValue() {
			return new RCCarrinhoRecord("");
		}

		public T[] ToArray<T>(Func<RCCarrinhoRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLCarrinhoRecordList recordlist, Func<RCCarrinhoRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLCarrinhoRecordList(RCCarrinhoRecord[] array) {
			RLCarrinhoRecordList result = new RLCarrinhoRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLCarrinhoRecordList ToList<T>(T[] array, Func <T, RCCarrinhoRecord> converter) {
			RLCarrinhoRecordList result = new RLCarrinhoRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLCarrinhoRecordList FromRestList<T>(RestList<T> restList, Func <T, RCCarrinhoRecord> converter) {
			RLCarrinhoRecordList result = new RLCarrinhoRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLCarrinhoRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCarrinhoRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCarrinhoRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLCarrinhoRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCCarrinhoRecord> NewList() {
			return new RLCarrinhoRecordList();
		}


	} // RLCarrinhoRecordList

	/// <summary>
	/// RecordList type <code>RLDisciplinaRecordList</code> that represents a record list of
	///  <code>Disciplina</code>
	/// </summary>
	[Serializable()]
	public partial class RLDisciplinaRecordList: GenericRecordList<RCDisciplinaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCDisciplinaRecord GetElementDefaultValue() {
			return new RCDisciplinaRecord("");
		}

		public T[] ToArray<T>(Func<RCDisciplinaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLDisciplinaRecordList recordlist, Func<RCDisciplinaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLDisciplinaRecordList(RCDisciplinaRecord[] array) {
			RLDisciplinaRecordList result = new RLDisciplinaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLDisciplinaRecordList ToList<T>(T[] array, Func <T, RCDisciplinaRecord> converter) {
			RLDisciplinaRecordList result = new RLDisciplinaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLDisciplinaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCDisciplinaRecord> converter) {
			RLDisciplinaRecordList result = new RLDisciplinaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLDisciplinaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDisciplinaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLDisciplinaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLDisciplinaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(3, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCDisciplinaRecord> NewList() {
			return new RLDisciplinaRecordList();
		}


	} // RLDisciplinaRecordList

	/// <summary>
	/// RecordList type <code>RLPessoaDesafioRecordList</code> that represents a record list of
	///  <code>PessoaDesafio</code>
	/// </summary>
	[Serializable()]
	public partial class RLPessoaDesafioRecordList: GenericRecordList<RCPessoaDesafioRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPessoaDesafioRecord GetElementDefaultValue() {
			return new RCPessoaDesafioRecord("");
		}

		public T[] ToArray<T>(Func<RCPessoaDesafioRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPessoaDesafioRecordList recordlist, Func<RCPessoaDesafioRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPessoaDesafioRecordList(RCPessoaDesafioRecord[] array) {
			RLPessoaDesafioRecordList result = new RLPessoaDesafioRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPessoaDesafioRecordList ToList<T>(T[] array, Func <T, RCPessoaDesafioRecord> converter) {
			RLPessoaDesafioRecordList result = new RLPessoaDesafioRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPessoaDesafioRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPessoaDesafioRecord> converter) {
			RLPessoaDesafioRecordList result = new RLPessoaDesafioRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPessoaDesafioRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaDesafioRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPessoaDesafioRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPessoaDesafioRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCPessoaDesafioRecord> NewList() {
			return new RLPessoaDesafioRecordList();
		}


	} // RLPessoaDesafioRecordList

	/// <summary>
	/// RecordList type <code>RLAtributoRecordList</code> that represents a record list of
	///  <code>Atributo</code>
	/// </summary>
	[Serializable()]
	public partial class RLAtributoRecordList: GenericRecordList<RCAtributoRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAtributoRecord GetElementDefaultValue() {
			return new RCAtributoRecord("");
		}

		public T[] ToArray<T>(Func<RCAtributoRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAtributoRecordList recordlist, Func<RCAtributoRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAtributoRecordList(RCAtributoRecord[] array) {
			RLAtributoRecordList result = new RLAtributoRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAtributoRecordList ToList<T>(T[] array, Func <T, RCAtributoRecord> converter) {
			RLAtributoRecordList result = new RLAtributoRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAtributoRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAtributoRecord> converter) {
			RLAtributoRecordList result = new RLAtributoRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAtributoRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAtributoRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAtributoRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAtributoRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(2, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAtributoRecord> NewList() {
			return new RLAtributoRecordList();
		}


	} // RLAtributoRecordList

	/// <summary>
	/// RecordList type <code>RLTurmaRecordList</code> that represents a record list of <code>Turma</code>
	/// </summary>
	[Serializable()]
	public partial class RLTurmaRecordList: GenericRecordList<RCTurmaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCTurmaRecord GetElementDefaultValue() {
			return new RCTurmaRecord("");
		}

		public T[] ToArray<T>(Func<RCTurmaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLTurmaRecordList recordlist, Func<RCTurmaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLTurmaRecordList(RCTurmaRecord[] array) {
			RLTurmaRecordList result = new RLTurmaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLTurmaRecordList ToList<T>(T[] array, Func <T, RCTurmaRecord> converter) {
			RLTurmaRecordList result = new RLTurmaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLTurmaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCTurmaRecord> converter) {
			RLTurmaRecordList result = new RLTurmaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLTurmaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLTurmaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLTurmaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLTurmaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCTurmaRecord> NewList() {
			return new RLTurmaRecordList();
		}


	} // RLTurmaRecordList

	/// <summary>
	/// RecordList type <code>RLConquistaRecordList</code> that represents a record list of
	///  <code>Conquista</code>
	/// </summary>
	[Serializable()]
	public partial class RLConquistaRecordList: GenericRecordList<RCConquistaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCConquistaRecord GetElementDefaultValue() {
			return new RCConquistaRecord("");
		}

		public T[] ToArray<T>(Func<RCConquistaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLConquistaRecordList recordlist, Func<RCConquistaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLConquistaRecordList(RCConquistaRecord[] array) {
			RLConquistaRecordList result = new RLConquistaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLConquistaRecordList ToList<T>(T[] array, Func <T, RCConquistaRecord> converter) {
			RLConquistaRecordList result = new RLConquistaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLConquistaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCConquistaRecord> converter) {
			RLConquistaRecordList result = new RLConquistaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLConquistaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLConquistaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLConquistaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLConquistaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(4, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCConquistaRecord> NewList() {
			return new RLConquistaRecordList();
		}


	} // RLConquistaRecordList

	/// <summary>
	/// RecordList type <code>RLHistoricoCompraRecordList</code> that represents a record list of
	///  <code>HistoricoCompra</code>
	/// </summary>
	[Serializable()]
	public partial class RLHistoricoCompraRecordList: GenericRecordList<RCHistoricoCompraRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCHistoricoCompraRecord GetElementDefaultValue() {
			return new RCHistoricoCompraRecord("");
		}

		public T[] ToArray<T>(Func<RCHistoricoCompraRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLHistoricoCompraRecordList recordlist, Func<RCHistoricoCompraRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLHistoricoCompraRecordList(RCHistoricoCompraRecord[] array) {
			RLHistoricoCompraRecordList result = new RLHistoricoCompraRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLHistoricoCompraRecordList ToList<T>(T[] array, Func <T, RCHistoricoCompraRecord> converter) {
			RLHistoricoCompraRecordList result = new RLHistoricoCompraRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLHistoricoCompraRecordList FromRestList<T>(RestList<T> restList, Func <T, RCHistoricoCompraRecord> converter) {
			RLHistoricoCompraRecordList result = new RLHistoricoCompraRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLHistoricoCompraRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLHistoricoCompraRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLHistoricoCompraRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLHistoricoCompraRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(6, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCHistoricoCompraRecord> NewList() {
			return new RLHistoricoCompraRecordList();
		}


	} // RLHistoricoCompraRecordList

	/// <summary>
	/// RecordList type <code>RLAlunoTurmaRecordList</code> that represents a record list of
	///  <code>AlunoTurma</code>
	/// </summary>
	[Serializable()]
	public partial class RLAlunoTurmaRecordList: GenericRecordList<RCAlunoTurmaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCAlunoTurmaRecord GetElementDefaultValue() {
			return new RCAlunoTurmaRecord("");
		}

		public T[] ToArray<T>(Func<RCAlunoTurmaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLAlunoTurmaRecordList recordlist, Func<RCAlunoTurmaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLAlunoTurmaRecordList(RCAlunoTurmaRecord[] array) {
			RLAlunoTurmaRecordList result = new RLAlunoTurmaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLAlunoTurmaRecordList ToList<T>(T[] array, Func <T, RCAlunoTurmaRecord> converter) {
			RLAlunoTurmaRecordList result = new RLAlunoTurmaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLAlunoTurmaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCAlunoTurmaRecord> converter) {
			RLAlunoTurmaRecordList result = new RLAlunoTurmaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLAlunoTurmaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAlunoTurmaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLAlunoTurmaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLAlunoTurmaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(3, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCAlunoTurmaRecord> NewList() {
			return new RLAlunoTurmaRecordList();
		}


	} // RLAlunoTurmaRecordList

	/// <summary>
	/// RecordList type <code>RLEscolaRecordList</code> that represents a record list of
	///  <code>Escola</code>
	/// </summary>
	[Serializable()]
	public partial class RLEscolaRecordList: GenericRecordList<RCEscolaRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCEscolaRecord GetElementDefaultValue() {
			return new RCEscolaRecord("");
		}

		public T[] ToArray<T>(Func<RCEscolaRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLEscolaRecordList recordlist, Func<RCEscolaRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLEscolaRecordList(RCEscolaRecord[] array) {
			RLEscolaRecordList result = new RLEscolaRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLEscolaRecordList ToList<T>(T[] array, Func <T, RCEscolaRecord> converter) {
			RLEscolaRecordList result = new RLEscolaRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLEscolaRecordList FromRestList<T>(RestList<T> restList, Func <T, RCEscolaRecord> converter) {
			RLEscolaRecordList result = new RLEscolaRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLEscolaRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLEscolaRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLEscolaRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLEscolaRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(2, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCEscolaRecord> NewList() {
			return new RLEscolaRecordList();
		}


	} // RLEscolaRecordList

	/// <summary>
	/// RecordList type <code>RLVinculoRecordList</code> that represents a record list of
	///  <code>Vinculo</code>
	/// </summary>
	[Serializable()]
	public partial class RLVinculoRecordList: GenericRecordList<RCVinculoRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCVinculoRecord GetElementDefaultValue() {
			return new RCVinculoRecord("");
		}

		public T[] ToArray<T>(Func<RCVinculoRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLVinculoRecordList recordlist, Func<RCVinculoRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLVinculoRecordList(RCVinculoRecord[] array) {
			RLVinculoRecordList result = new RLVinculoRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLVinculoRecordList ToList<T>(T[] array, Func <T, RCVinculoRecord> converter) {
			RLVinculoRecordList result = new RLVinculoRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLVinculoRecordList FromRestList<T>(RestList<T> restList, Func <T, RCVinculoRecord> converter) {
			RLVinculoRecordList result = new RLVinculoRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLVinculoRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLVinculoRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLVinculoRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLVinculoRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(2, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCVinculoRecord> NewList() {
			return new RLVinculoRecordList();
		}


	} // RLVinculoRecordList

	/// <summary>
	/// RecordList type <code>RLStatusDesafioRecordList</code> that represents a record list of
	///  <code>StatusDesafio</code>
	/// </summary>
	[Serializable()]
	public partial class RLStatusDesafioRecordList: GenericRecordList<RCStatusDesafioRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCStatusDesafioRecord GetElementDefaultValue() {
			return new RCStatusDesafioRecord("");
		}

		public T[] ToArray<T>(Func<RCStatusDesafioRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLStatusDesafioRecordList recordlist, Func<RCStatusDesafioRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLStatusDesafioRecordList(RCStatusDesafioRecord[] array) {
			RLStatusDesafioRecordList result = new RLStatusDesafioRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLStatusDesafioRecordList ToList<T>(T[] array, Func <T, RCStatusDesafioRecord> converter) {
			RLStatusDesafioRecordList result = new RLStatusDesafioRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLStatusDesafioRecordList FromRestList<T>(RestList<T> restList, Func <T, RCStatusDesafioRecord> converter) {
			RLStatusDesafioRecordList result = new RLStatusDesafioRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLStatusDesafioRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLStatusDesafioRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLStatusDesafioRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLStatusDesafioRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = new BitArray(2, false);
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCStatusDesafioRecord> NewList() {
			return new RLStatusDesafioRecordList();
		}


	} // RLStatusDesafioRecordList
}
