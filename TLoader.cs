using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Lib.Logger;
using Lib.LoggerWG;
namespace Lib.LoggerViewer {
	class TLoader {
		readonly string _fileName;// = "${basedir}/logs/current.csv"
		readonly string _archiveFileName;// = "${basedir}/logs/archive/{#}.csv"
										 //        readonly string _fileType;
		readonly NLog.Layouts.CsvColumnDelimiterMode _delimiter;
		//        readonly string _customColumnDelimiter;
		//        readonly bool _withHeader;
		readonly string[] _columnType = null;
		public DateTime LastTime = DateTime.MinValue;
		public DateTime FirstTime = DateTime.MinValue;
		int _maxRec;
		DateTime _start;
		DateTime _end;
		public void CheckLastTime() {
			if (System.IO.File.Exists(_fileName)) {
				LastTime = System.IO.File.GetLastWriteTime(_fileName);
			}
			else
				LastTime = DateTime.MinValue;
		}
		readonly System.Collections.Generic.List<TLoggerRec> _list;
		public System.Collections.Generic.List<TLoggerRec> List { get { return _list; } }
		public void Load(int maxRec, DateTime start, DateTime end) {
			if (maxRec > 0) {
				_maxRec = maxRec;
				_start = DateTime.MinValue;
				_end = DateTime.Now;
			}
			else {
				_maxRec = int.MaxValue;
				_start = start;
				_end = end;
			}
			_list.Clear();
			Task();
		}
		public TLoader(string fileConfig, Encoding encoding) {
			_list = new System.Collections.Generic.List<TLoggerRec>();
			_encoding = encoding;
			XDocument xDoc = XDocument.Load(fileConfig, System.Xml.Linq.LoadOptions.None);
			XElement element = xDoc.Elements().First();
			if (element != null) {
				element = element.Elements().First();
				if (element != null) {
					IEnumerable<XElement> targets = element.Elements();
					foreach (XElement target in targets) {
						if (target.Name == "{http://www.nlog-project.org/schemas/NLog.xsd}target") {
							bool isFile = false;
							_fileName = "";
							_archiveFileName = "";
							IEnumerable<XAttribute> targetAttr = target.Attributes();
							foreach (var item in targetAttr) {
								if (item.Name == "fileName") {
									_fileName = item.Value.Replace("/", "\\");
									_fileName = _fileName.Replace("${basedir}", System.IO.Path.GetDirectoryName(fileConfig));
								}
								else if (item.Name == "{http://www.w3.org/2001/XMLSchema-instance}type") {
									isFile = item.Value == "File";
								}
								else if (item.Name == "archiveFileName") {
									_archiveFileName = item.Value.Replace("/", "\\");
									_archiveFileName = _archiveFileName.Replace("${basedir}", System.IO.Path.GetDirectoryName(fileConfig));
								}
							}
							if (isFile && !string.IsNullOrEmpty(_fileName)) {
								IEnumerable<XElement> layouts = target.Elements();
								foreach (XElement layout in layouts) {
									if (layout.Name == "{http://www.nlog-project.org/schemas/NLog.xsd}layout") {
										/*                                        _customColumnDelimiter = "";
																				_customColumnDelimiter = ";";
																				_fileType = "";*/
										//_withHeader = false;
										IEnumerable<XAttribute> attrs = layout.Attributes();
										foreach (var item in attrs) {
											if (item.Name == "delimiter") {
												switch (item.Value.ToUpper()) {
													case "AUTO":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Auto;
														break;
													case "COMMA":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Comma;
														break;
													case "SEMICOLON":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Semicolon;
														break;
													case "TAB":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Tab;
														break;
													case "PIPE":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Pipe;
														break;
													case "SPACE":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Space;
														break;
													case "CUSTOM":
														_delimiter = NLog.Layouts.CsvColumnDelimiterMode.Custom;
														break;
												}
											}
											else if (item.Name == "customColumnDelimiter") {
												//_customColumnDelimiter = item.Value;
											}
											else if (item.Name == "{http://www.w3.org/2001/XMLSchema-instance}type") {
												//                                                _fileType = item.Value;
											}
											else if (item.Name == "withHeader") {
												//_withHeader = item.Value == "true";
											}
										}
										IEnumerable<XElement> columns = layout.Elements();
										System.Collections.Generic.List<string> lc = new System.Collections.Generic.List<string>();
										foreach (XElement column in columns) {
											if (column.Name == "{http://www.nlog-project.org/schemas/NLog.xsd}column") {
												XAttribute attr = column.Attribute("name");
												if (attr != null) {
													lc.Add(attr.Value);
												}
											}
										}
										_columnType = lc.ToArray();
									}
								}
							}
						}
						if (_columnType != null)
							break;
					}
				}
			}
		}
		public void Task() {
			try {
				int count = 0;
				string file = "";
				if (_end > DateTime.MinValue) {
					DateTime dt = _end;
					DateTime dtic = new DateTime(LastTime.Year, LastTime.Month, LastTime.Day, 0, 0, 0);
					if (dtic < dt) {
						file = "";
						if (_fileName != null) {
							if (System.IO.File.Exists(_fileName))
								file = _fileName;
							else {
								string sdt = string.Format("{0:D4}-{1:D2}-{2:D2}", LastTime.Year, LastTime.Month,
									LastTime.Day);
								file = _fileName.Replace("current", sdt);
								if (!System.IO.File.Exists(file)) {
									file = _fileName.Replace("${shortdate}", sdt);
									if (!System.IO.File.Exists(file)) {
										file = "";
									}
								}
							}
						}
						if (!string.IsNullOrEmpty(file)) {
							try {
								bool forward;
								if (LastTime < _end) {
									if (_start < dtic)
										forward = false;
									else
										forward = true;
								}
								else {
									if (_start < dtic)
										forward = false;
									else
										forward = (_start - dtic) > (LastTime - _end);
								}
								count = PrivParceCvs(file, forward, count);
							}
							catch (Exception e) {
								TLoggerContainer.NLogger?.Log(
									TLoggerGrid.Fatal("NLogViewr", "Загрузка данных", _start + "-" + dtic + "|" + LastTime + "-" + _end, e));
							}
						}
						DateTime tmp = DateTime.MinValue.AddDays(1);
						if (dt > tmp)
							dt = dt.AddDays(-1);
					}
					dtic = new DateTime(_start.Year, _start.Month, _start.Day, 0, 0, 0);
					while ((dt >= dtic) && (count < _maxRec)) {
						string sdt = string.Format("{0:D4}-{1:D2}-{2:D2}", dt.Year, dt.Month, dt.Day);
						if (string.IsNullOrEmpty(_archiveFileName)) {
							if (_fileName != null) {
								// = "${basedir}/logs/current.csv"
								file = _fileName.Replace("current", sdt);
								if (!System.IO.File.Exists(file)) {
									file = _fileName.Replace("${shortdate}", sdt);
									if (!System.IO.File.Exists(file)) {
										file = "";
									}
								}
							}
						}
						else {
							// = "${basedir}/logs/archive/{#}.csv"
							file = _archiveFileName.Replace("{#}", sdt);
							if (!System.IO.File.Exists(file)) {
								file = "";
							}
						}
						if (!string.IsNullOrEmpty(file)) {
							try {
								bool forward;
								if (LastTime < _end) {
									if (_start < dtic)
										forward = false;
									else
										forward = true;
								}
								else {
									if (_start < dtic)
										forward = false;
									else
										forward = (_start - dtic) > (LastTime - _end);
								}
								count = PrivParceCvs(file, forward, count);
							}
							catch (Exception e) {
								TLoggerContainer.NLogger?.Log(
									TLoggerGrid.Fatal("NLogViewr", "Загрузка данных", _start + "-" + dtic + "|" + LastTime + "-" + _end, e));
							}
						}
						DateTime tmp = DateTime.MinValue.AddDays(1);
						if (dt > tmp)
							dt = dt.AddDays(-1);
					}
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("NLogViewr", "Загрузка данных", "", e));
			}
		}
		int PrivParceCvs(string file, bool forward, int count) {
			try {
				if (forward) {
					Stack<TLoggerRec> stack = PrivGetCsvParsedForward(file, _delimiter);
					if (stack != null) {
						bool pw_start = Lib.WF.ProgressWindow.TControl.ProgressWindowCheckStart(stack.Count);
						while (stack.Count > 0) {
							Lib.WF.ProgressWindow.TControl.ProgressWindowIncrement(1);
							count++;
							TLoggerRec rec = stack.Pop();
							if (count < _maxRec)
								_list.Add(rec);
						}
						Lib.WF.ProgressWindow.TControl.ProgressWindowCheckEnd(pw_start);
					}
				}
				else {
					Queue<TLoggerRec> queue = PrivGetCsvParsedBackward(file, _delimiter);
					if (queue != null) {
						bool pw_start = Lib.WF.ProgressWindow.TControl.ProgressWindowCheckStart(queue.Count);
						while (queue.Count > 0) {
							Lib.WF.ProgressWindow.TControl.ProgressWindowIncrement(1);
							count++;
							TLoggerRec rec = queue.Dequeue();
							if (count < _maxRec)
								_list.Add(rec);
						}
						Lib.WF.ProgressWindow.TControl.ProgressWindowCheckEnd(pw_start);
					}
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("NLogViewr", "Обработка файла", "", e));
			}
			return count;
		}
		byte _charDelimiter = 0x3b;
		void PrivSetDelimiter(NLog.Layouts.CsvColumnDelimiterMode delimiter) {
			switch (delimiter) {
				case NLog.Layouts.CsvColumnDelimiterMode.Comma:
					_charDelimiter = 0x2c;
					break;
				case NLog.Layouts.CsvColumnDelimiterMode.Tab:
					_charDelimiter = 0x09;
					break;
				case NLog.Layouts.CsvColumnDelimiterMode.Pipe:
					_charDelimiter = 0x7c;
					break;
				case NLog.Layouts.CsvColumnDelimiterMode.Space:
					_charDelimiter = 0x20;
					break;
				default:
					_charDelimiter = 0x3b;
					break;
			}
		}
		static bool PrivRead(string file, out byte[] buffer) {
			try {
				System.IO.FileInfo fileInfo = new System.IO.FileInfo(file);
				if (fileInfo.Exists) {
					long size = fileInfo.Length;
					int isize = (int)size;
					using (System.IO.FileStream fileStream = new System.IO.FileStream(file,
						System.IO.FileMode.Open,
						System.IO.FileAccess.Read,
						System.IO.FileShare.ReadWrite,
						isize,
						System.IO.FileOptions.SequentialScan)) {
						buffer = new byte[size];
						int i = fileStream.Read(buffer, 0, isize);
					}
					return (buffer.Length > 0 && buffer.Length == isize);
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("Разбор CSV", "Чтение файла", "", e));
			}
			buffer = Array.Empty<byte>();
			return false;
		}
		readonly Encoding _encoding;
		/*
                bool _getCSVParsed(string file, NLog.Layouts.CsvColumnDelimiterMode delimiter,
                        out Stack<Lib.LoggerWG .TLoggerRec> stack,
                        out Queue<Lib.LoggerWG .TLoggerRec> queue,
                        WF.ProgressWindow.IProgressCallback pg, bool forward, bool log) {
                    stack = null;
                    queue = null;
                    PrivSetDelimiter(delimiter);
                    if (log)
                        Logger.TLoggerContainer.NLogger?.Log(Logger.TLoggerContainer.Info("Разбор CSV", "Чтение файла", string.Format("{0} начато", file)));
                    pg.SetText(System.IO.Path.GetFileNameWithoutExtension(file));
                    byte[] buffer;
                    if (PrivRead(file, out buffer)) {
                        if (log)
                            Logger.TLoggerContainer.NLogger?.Log(Logger.TLoggerContainer.Info("Разбор CSV", "Чтение файла", string.Format("{0} закончено", file)));
                        int length = buffer.Length;
                        pg.SetRange(0, length);
                        if (log)
                            Logger.TLoggerContainer.NLogger?.Log(Logger.TLoggerContainer.Info("Разбор CSV", "Разбор строк", string.Format("{0}, размер {1}, начат", file, length)));
                        if (forward) {
                            stack = new Stack<Lib.LoggerWG .TLoggerRec>();
                            int i = 0;
                            while (i < length) {
                                int iold = i;
                                Lib.LoggerWG .TLoggerRec rec = PrivReadForwardRec(buffer, length, ref i);
                                if (rec != null) {
                                    if (rec.Time < _start)
                                        continue;
                                    if (rec.Time > _end)
                                        break;
                                    stack.Push(rec);
                                }
                                pg.Increment(i - iold);
                            }
                        } else {
                            queue = new Queue<Lib.LoggerWG .TLoggerRec>();
                            int i = length - 1;
                            while (i >= 0) {
                                int iold = i;
                                Lib.LoggerWG .TLoggerRec rec = PrivReadBackwardRec(buffer, ref i);
                                if (rec != null) {
                                    if (rec.Time < _start)
                                        break;
                                    if (rec.Time > _end)
                                        continue;
                                    queue.Enqueue(rec);
                                }
                                pg.Increment(iold - i);
                            }
                        }
                        if (log)
                            Logger.TLoggerContainer.NLogger?.Log(Logger.TLoggerContainer.Info("Разбор CSV", "Разбор строк", string.Format("{0}, закончен", file)));
                        return true;
                    }
                    return false;
                }
        */
		Stack<TLoggerRec> PrivGetCsvParsedForward(string file, NLog.Layouts.CsvColumnDelimiterMode delimiter) {
			Stack<TLoggerRec> stack = null;
			PrivSetDelimiter(delimiter);
			if (PrivRead(file, out byte[] buffer)) {
				int length = buffer.Length;
				bool pw_start = Lib.WF.ProgressWindow.TControl.ProgressWindowCheckStart(length);
				stack = new Stack<TLoggerRec>();
				int i = 0;
				while (i < length) {
					int iold = i;
					TLoggerRec rec = PrivReadForwardRec(buffer, length, ref i);
					if (rec != null) {
						if (rec.Time < _start)
							continue;
						if (rec.Time > _end)
							break;
						stack.Push(rec);
					}
					Lib.WF.ProgressWindow.TControl.ProgressWindowIncrement(i - iold);
				}
				Lib.WF.ProgressWindow.TControl.ProgressWindowCheckEnd(pw_start);
			}
			return stack;
		}
		Queue<TLoggerRec> PrivGetCsvParsedBackward(string file, NLog.Layouts.CsvColumnDelimiterMode delimiter) {
			Queue<TLoggerRec> queue = null;
			PrivSetDelimiter(delimiter);
			if (PrivRead(file, out byte[] buffer)) {
				int length = buffer.Length;
				bool pw_start = Lib.WF.ProgressWindow.TControl.ProgressWindowCheckStart(length);
				queue = new Queue<TLoggerRec>();
				int i = length - 1;
				while (i >= 0) {
					int iold = i;
					TLoggerRec rec = PrivReadBackwardRec(buffer, ref i);
					if (rec != null) {
						if (rec.Time < _start)
							break;
						if (rec.Time > _end)
							continue;
						queue.Enqueue(rec);
					}
					Lib.WF.ProgressWindow.TControl.ProgressWindowIncrement(iold - i);
				}
				Lib.WF.ProgressWindow.TControl.ProgressWindowCheckEnd(pw_start);
			}
			return queue;
		}
		TLoggerRec PrivReadForwardRec(byte[] buffer, int end, ref int i) {
			try {
				System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
				while (i < end) {
					list.Add(PrivReadForwardField(buffer, end, ref i));
					if (buffer[i] == 0x0d) {
						if ((i + 1) < end) {
							if (buffer[i + 1] == 0x0a)
								i++;
							i++;
						}
						break;
					}
					else
						i++;
				}
				string[] columnType = list.ToArray();
				if (_columnType != null) {
					int _columnTypeCount = _columnType.GetLength(0);
					int columnTypeCount = columnType.GetLength(0);
					int header = 0;
					for (int k = 0; (k < _columnTypeCount) && (k < columnTypeCount); k++) {
						if (columnType[k] == _columnType[k])
							header++;
					}
					if (header == 0)
						return new TLoggerRec(list, _columnType);
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("Разбор CSV", "Разбор строк", "", e));
			}
			return null;
		}
		string PrivReadForwardField(byte[] buffer, int end, ref int i) {
			System.Collections.Generic.List<byte> str = new System.Collections.Generic.List<byte>();
			try {
				if (i < end) {
					bool quote = buffer[i] == 0x22;
					if (quote)
						i++;
					while (i < end) {
						if (quote) {
							if (buffer[i] == 0x22) {
								if ((i + 1) < end) {
									if ((buffer[i + 1] == _charDelimiter) || (buffer[i + 1] == 0x0d)) {
										i++;
										break;
									}
								}
								else
									break;
							}
						}
						else if ((buffer[i] == _charDelimiter) || (buffer[i] == 0x0d))
							break;
						str.Add(buffer[i]);
						i++;
					}
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("Разбор CSV", "Разбор полей", "", e));
			}
			return new string(_encoding.GetChars(str.ToArray()));
			;
		}
		TLoggerRec PrivReadBackwardRec(byte[] buffer, ref int i) {
			try {
				Stack<string> list = new Stack<string>();
				while (i >= 0) {
					if (buffer[i] == 0x0a)
						i--;
					else if (buffer[i] == 0x0d)
						i--;
					else {
						list.Push(PrivReadBackwardField(buffer, ref i));
						if (i >= 0) {
							if (buffer[i] == 0x0a) {
								i--;
								if (i >= 0) {
									if (buffer[i] == 0x0a)
										i--;
								}
								break;
							}
							else
								i--;
						}
					}
				}
				if (_columnType != null)
					return new TLoggerRec(list, _columnType);
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("Разбор CSV", "Разбор строк", "", e));
			}
			return null;
		}
		string PrivReadBackwardField(byte[] buffer, ref int i) {
			Stack<byte> str = new Stack<byte>();
			try {
				if (i >= 0) {
					bool quote = (buffer[i] == 0x22);
					if (quote)
						i--;
					while (i >= 0) {
						if (quote) {
							if (buffer[i] == 0x22) {
								i--;
								if (i >= 0) {
									if (buffer[i] == _charDelimiter) {
										i--;
										break;
									}
									if (buffer[i] == 0x0a) {
										i -= 2;
										break;
									}
								}
								else
									break;
							}
						}
						else if (buffer[i] == _charDelimiter) {
							break;
						}
						else if (buffer[i] == 0x0a) {
							break;
						}
						str.Push(buffer[i]);
						i--;
					}
				}
			}
			catch (Exception e) {
				TLoggerContainer.NLogger?.Log(
					TLoggerGrid.Fatal("Разбор CSV", "Разбор полей", "", e));
			}
			return new string(_encoding.GetChars(str.ToArray()));
			;
		}
	}
}
