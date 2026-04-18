using System;
using System.Text;
using System.Windows.Forms;

namespace Lib.LoggerViewer {
	public partial class UCViewGrid : UserControl {
		protected TLoggerList LoggerList = new TLoggerList(Encoding.GetEncoding("utf-8"));
		public UCViewGrid() {
			InitializeComponent();
			DevExpress.XtraEditors.WindowsFormsSettings.ColumnFilterPopupMode = DevExpress.XtraEditors.ColumnFilterPopupMode.Excel;
			l_LastTime.Text = "";
			tLoggerListBindingSource.SuspendBinding();
			// 
			// tLoggerListBindingSource
			// 
			//this.tLoggerListBindingSource.DataSource = typeof(TLoggerList);
			tLoggerListBindingSource.DataSource = LoggerList;
			tLoggerListBindingSource.ResumeBinding();
			de_TimePoint.DateTime = DateTime.Now;
		}
		DateTime _end = DateTime.Now;
		DateTime _start = DateTime.Now;
		int _lastRec = 0;
		string _nLogConfig = "";
		public string AxNLogConfig {
			get { return _nLogConfig; }
			set {
				string nLogConfig = value;
				if (string.Compare(_nLogConfig, value, StringComparison.InvariantCultureIgnoreCase) != 0) {
					if (!string.IsNullOrEmpty(_nLogConfig))
						LoggerList.Remove(_nLogConfig);
					_nLogConfig = nLogConfig;
					if (System.IO.File.Exists(_nLogConfig)) {
						if (LoggerList.Add(_nLogConfig)) {
							LoggerList.CheckLastTime();
							de_TimePoint.DateTime = LoggerList.LastTime;
							l_LastTime.Text = "Последняя запись " + LoggerList.LastTime;
						}
					}
				}
			}
		}
		public void SelectChanged(object sender, EventArgs e) {
			if (LoggerList != null) {
				bool pw_start = Lib.WF.ProgressWindow.TControl.ProgressWindowCheckStart(1);
				tLoggerListBindingSource.SuspendBinding();
				//_selectedGapChanged(null, null);
				LoggerList.Load(_lastRec, _start, _end);
				tLoggerListBindingSource.DataSource = LoggerList;
				tLoggerListBindingSource.ResumeBinding();
				Lib.WF.ProgressWindow.TControl.ProgressWindowCheckEnd(pw_start);
			}
		}
		private void UCViewGrid_Load(object sender, EventArgs e) {
			/*if (cb_TimeFilterType.SelectedIndex == 0) {//Последние
                se_Count.Visible = true;
                ts_Gap.Visible = false;
                de_TimePoint.Visible = false;
            } else */
			if (cb_TimeFilterType.SelectedIndex == 0) {//От последней
				se_Count.Visible = false;
				ts_Gap.Visible = true;
				de_TimePoint.Visible = false;
			}
			else if (cb_TimeFilterType.SelectedIndex == 1) {//От заданного
				se_Count.Visible = false;
				ts_Gap.Visible = true;
				de_TimePoint.Visible = true;
			}
		}
		void MemoSet() {
			if (_focusedColumn != null) {
				if (_focusedRowHandle >= 0) {
					memoEdit1.Text = gc_View.FocusedValue as string;
				}
			}
		}
		DevExpress.XtraGrid.Columns.GridColumn _focusedColumn = null;
		int _focusedRowHandle = -1;
		private void PrivGcViewFocusedColumnChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs e) {
			_focusedColumn = e.FocusedColumn;
			MemoSet();
		}
		private void PrivGcViewFocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) {
			_focusedRowHandle = e.FocusedRowHandle;
			MemoSet();
		}
		protected void PrivSelectedGapChanged(object sender, EventArgs e) {
			bt_Refresh.Enabled = false;
			if (LoggerList != null) {
				LoggerList.CheckLastTime();
				l_LastTime.Text = "Последняя запись " + LoggerList.LastTime;
				/*if (cb_TimeFilterType.SelectedIndex == 0) {//Последние
                    Logger.TLoggerContainer.NLogger?.Log(
                        Lib.LoggerWG .TLoggerContainer.Trace("UCViewGrid", "_selectedGapChanged", "Последние"));
                    se_Count.Visible = true;
                    _lastRec = decimal.ToInt32(se_Count.Value);
                    _end = _loggerList.LastTime;
                    _start = DateTime.MinValue;
                    bt_Refresh.Enabled = _lastRec > 0;
                    ts_Gap.Visible = false;
                    de_TimePoint.Visible = false;
                    Logger.TLoggerContainer.NLogger?.Log(
                        Lib.LoggerWG .TLoggerContainer.Trace("UCViewGrid", "_selectedGapChanged", "start "+ _start));
                    Logger.TLoggerContainer.NLogger?.Log(
                        Lib.LoggerWG .TLoggerContainer.Trace("UCViewGrid", "_selectedGapChanged", "end " + _end));
                } else */
				if (cb_TimeFilterType.SelectedIndex == 0) {//От последней
					se_Count.Visible = false;
					ts_Gap.Visible = true;
					_end = LoggerList.LastTime;
					bt_Refresh.Enabled = ts_Gap.TimeSpan > new TimeSpan(0, 0, 0, 0);
					if (bt_Refresh.Enabled) {
						if (_end > (DateTime.MinValue + ts_Gap.TimeSpan))
							_start = _end - ts_Gap.TimeSpan;
						else
							_start = DateTime.MinValue;
					}
					_lastRec = 0;
					de_TimePoint.Visible = false;
				}
				else if (cb_TimeFilterType.SelectedIndex == 1) {//От заданного
					se_Count.Visible = false;
					ts_Gap.Visible = true;
					de_TimePoint.Visible = true;
					_start = de_TimePoint.DateTime;
					_end = _start + ts_Gap.TimeSpan;
					if (_end > LoggerList.LastTime)
						_end = LoggerList.LastTime;
					_lastRec = 0;
					bt_Refresh.Enabled = ts_Gap.TimeSpan > new TimeSpan(0, 0, 0, 0);
				}
			}
		}
		private void BtSaveClick(object sender, System.EventArgs e) {
			dlg_SaveFile.InitialDirectory = Application.StartupPath + @"\data\";
			dlg_SaveFile.FileName = string.Format("select_{0:ddMMyyyy_HHmm}.csv", DateTime.Now);
			dlg_SaveFile.Filter = "csv files (*.csv)|*.csv";
			dlg_SaveFile.ShowDialog();
			if (dlg_SaveFile.FileName != "")
				gc_View.ExportToCsv(dlg_SaveFile.FileName);
		}
	}
}
