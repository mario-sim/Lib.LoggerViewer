using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Lib.LoggerWG;
namespace Lib.LoggerViewer {
	public class TLoggerRec : TLoggerBrifRec {
		/*        public TLoggerRec(NLog.LogEventInfo logEvent) : base(logEvent) {
                    _domain = "";
                    _machinename = "";
                    _processname = "";
                    if (logEvent.UserStackFrame == null) {
                        _callsite = "";
                        _callsitefilename = "";
                        _callsitelinenumber = 0;
                    } else {
                        _callsite = logEvent.UserStackFrame.ToString();
                        _callsitefilename = logEvent.UserStackFrame.GetFileName();
                        _callsitelinenumber = logEvent.UserStackFrame.GetFileLineNumber();
                    }
                    if (logEvent.StackTrace == null)
                        _stacktrace = "";
                    else
                        _stacktrace = logEvent.StackTrace.ToString();
                    _time = DateTime.UtcNow;
                    _sequenceid = logEvent.SequenceID;
                }*/
		public TLoggerRec(Stack<string> list, string[] columnType):base() {
			int columnTypeCount = columnType.GetLength(0);
			int i = 0;
			foreach (var item in list) {
				if (i < columnTypeCount)
					FromArray(columnType[i], item);
				else
					break;
				i++;
			}
		}
		public TLoggerRec(System.Collections.Generic.List<string> list, string[] columnType) : base() {
			int columnTypeCount = columnType.GetLength(0);
			int i = 0;
			foreach (var item in list) {
				if (i < columnTypeCount)
					FromArray(columnType[i], item);
				else
					break;
				i++;
			}
		}
		protected override bool FromArray(string name, string item) {
			if (base.FromArray(name, item)) {
				switch (name) {
					case "domain":
						_domain = item;
						return false;
					case "machinename":
						_machinename = item;
						return false;
					case "processid":
						if (!int.TryParse(item, out _processid))
							_processid = 0;
						return false;
					case "processname":
						_processname = item;
						return false;
					case "processtime":
						_processtime = item;
						return false;
					case "threadid":
						if (!int.TryParse(item, out _threadid))
							_threadid = 0;
						return false;
					case "threadname":
						_threadname = item;
						return false;
					case "callsite":
						_callsite = item;
						return false;
					case "callsite-filename":
						_callsitefilename = item;
						return false;
					case "callsite-linenumber":
						if (!int.TryParse(item, out _callsitelinenumber))
							_callsitelinenumber = 0;
						return false;
					case "stacktrace":
						_stacktrace = item;
						return false;
				}
			}
			return true;
		}
		protected string _domain;
		[Description("Текущий домен приложения.")]
		[DataType(DataType.Text)]
		[DisplayName("Домен")]
		public string Domain {
			get { return _domain; }
			set { if (_domain != value) { _domain = value; OnPropertyChanged(); } }
		}
		protected string _machinename;
		[Description("Имя машины, на которой запущен процесс.")]
		[DataType(DataType.Text)]
		[DisplayName("Компьютер")]
		public string MachineName {
			get { return _machinename; }
			set { if (_machinename != value) { _machinename = value; OnPropertyChanged(); } }
		}
		protected int _processid;
		[Description("Идентификатор текущего процесса.")]
		[DataType(DataType.Custom)]
		[DisplayName("ID процесса")]
		public int ProcessID {
			get { return _processid; }
			set { if (_processid != value) { _processid = value; OnPropertyChanged(); } }
		}
		protected string _processname;
		[Description("Имя текущего процесса.")]
		[DataType(DataType.Text)]
		[DisplayName("Имя процесса")]
		public string ProcessName {
			get { return _processname; }
			set { if (_processname != value) { _processname = value; OnPropertyChanged(); } }
		}
		protected string _processtime;
		[Description("Время процесса в формате ЧЧ:мм:сс.ммм.")]
		[DataType(DataType.Text)]
		[DisplayName("Время процесса")]
		public string ProcessTime {
			get { return _processtime; }
			set { if (_processtime != value) { _processtime = value; OnPropertyChanged(); } }
		}
		protected int _threadid;
		[Description("Идентификатор текущего потока.")]
		[DataType(DataType.Custom)]
		[DisplayName("ID потока")]
		public int ThreadID {
			get { return _threadid; }
			set { if (_threadid != value) { _threadid = value; OnPropertyChanged(); } }
		}
		protected string _threadname;
		[Description("Имя текущего потока.")]
		[DataType(DataType.Text)]
		[DisplayName("имя потока")]
		public string ThreadName {
			get { return _threadname; }
			set { if (_threadname != value) { _threadname = value; OnPropertyChanged(); } }
		}
		protected string _callsite;
		[Description("Область вызова (имя класса, имя метода и информация об источнике)")]
		[DataType(DataType.Text)]
		[DisplayName("Область вызова")]
		public string CallSite {
			get { return _callsite; }
			set { if (_callsite != value) { _callsite = value; OnPropertyChanged(); } }
		}
		protected string _callsitefilename;
		[Description("Имя файла источника места вызова.")]
		[DataType(DataType.Text)]
		[DisplayName("Файл исходника")]
		public string CallSiteFileName {
			get { return _callsitefilename; }
			set { if (_callsitefilename != value) { _callsitefilename = value; OnPropertyChanged(); } }
		}
		protected int _callsitelinenumber;
		[Description("Номер строки источника места вызова.")]
		[DataType(DataType.Custom)]
		[DisplayName("Номер строки в файле")]
		public int CallSiteLineNumber {
			get { return _callsitelinenumber; }
			set { if (_callsitelinenumber != value) { _callsitelinenumber = value; OnPropertyChanged(); } }
		}
		protected string _stacktrace;
		[Description("Вывести трассировку стека")]
		[DataType(DataType.Text)]
		[DisplayName("Стек")]
		public string StackTrace {
			get { return _stacktrace; }
			set { if (_stacktrace != value) { _stacktrace = value; OnPropertyChanged(); } }
		}
		public override string GetHeader() {
			return "Time; SequenceID; Level; Domain; MachineName; ProcessID; ProcessName; ProcessTime;" +
				   " ThreadID; ThreadName; Actor; Action; Message;" +
				   " CallSite; CallSiteFileName; CallSiteLineNumber; StackTrace; Exception";
		}
		public override string ToString() {
			return
				ToField(Time.ToString("yyyy-MM-dd HH:mm:ss.ffff")) + ";" +
//				SequenceID.ToString() + ";" +
				ToField(Level) + ";" +
				ToField(Domain ?? "") + ";" +
				ToField(MachineName ?? "") + ";" +
				ProcessID.ToString() + ";" +
				ToField(ProcessName ?? "") + ";" +
				ToField(ProcessTime ?? "") + ";" +
				ThreadID.ToString() + ";" +
				ToField(ThreadName ?? "") + ";" +
				ToField(Actor) + ";" +
				ToField(Action) + ";" +
				ToField(Message) + ";" +
				ToField(CallSite ?? "") + ";" +
				ToField(CallSiteFileName ?? "") + ";" +
				CallSiteLineNumber.ToString() + ";" +
				ToField(StackTrace ?? "") + ";" +
				ToField(Exception);
		}
	}
}
