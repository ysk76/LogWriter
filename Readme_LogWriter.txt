LogWriter.dll

クラス名：Logger

InitLogger(string systemName)
引数にはシステム名を渡す。
ディレクトリ名がUser/AppData/Local/システム名になる。
ディレクトリがなければ自動作成。
ディレクトリ直下のログファイルは世代管理(10世代)
10以上になると古いログファイルから自動削除されていく


Info(string message)
通常ログを出力
引数はログに出力するメッセージを渡す


Error(string message)
エラーログを出力
引数はログに出力するメッセージを渡す


ZipLogger(string systemName)
ログをzipファイルでデスクトップに作成



以上

