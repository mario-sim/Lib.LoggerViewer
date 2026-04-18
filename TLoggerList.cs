using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace Lib.LoggerViewer {
	public class TLoggerList : BindingList<TLoggerRec> {
        readonly Encoding _encoding;
        private readonly Dictionary<string, TLoader> _list;
        public TLoggerList(Encoding encoding) {
            _list = new Dictionary<string, TLoader>();
			_encoding = encoding;
        }
        public DateTime LastTime = DateTime.MinValue;
        public DateTime FirstTime = DateTime.MinValue;
        public void CheckLastTime() {
            LastTime = DateTime.MinValue;
            foreach (var item in _list) {
                item.Value.CheckLastTime();
                if (item.Value.LastTime > LastTime)
                    LastTime = item.Value.LastTime;
            }
        }
        public bool Add(string fileConfig) {
            if (_list.TryGetValue(fileConfig, out _))
                System.Windows.Forms.MessageBox.Show(string.Format("Файл {0} уже добавлен", fileConfig), "Сообщение", System.Windows.Forms.MessageBoxButtons.OK);
            else {
                TLoader loader = new TLoader(fileConfig, _encoding);
                _list.Add(fileConfig, loader);
                //                loader.CheckLastTime();
                return true;
            }
            return false;
        }
        public void Remove(string fileConfig) {
            _list.Remove(fileConfig);
        }
        public void Load(int maxRec, DateTime start, DateTime end) {
            this.Clear();
            foreach (var item in _list) {
                item.Value.Load(maxRec, start, end);
                System.Collections.Generic.List<TLoggerRec> list = item.Value.List;
                foreach (var rec in list)
                    Add(rec);
            }
        }
    }
}