using System;
using System.Windows.Forms;

namespace KeyboardChatterBlocker
{
    /// <summary>
    /// 集中存放简体中文界面文案（Designer 保持英文原样，运行时由 ApplyLocalization 套用）。
    /// 注意：这里只放「显示用」文本，绝不要放持久化标识
    /// （config.txt 的设置名、CSV/日志里的键名、measure_from 的 Press/Release 取值等），
    /// 否则旧配置和旧数据将无法读取。
    /// </summary>
    public static class Lang
    {
        // ---- 应用与窗口标题 ----
        public const string AppName = "键盘连击屏蔽器";
        public const string NeedInputTitle = AppName + "：等待输入";
        public const string KeyConfigurationTitle = AppName + " - 按键配置";
        public const string VersionPrefix = "版本：";

        // ---- 主界面：选项卡 ----
        public const string TabChatterLog = "连击日志";
        public const string TabStats = "统计";
        public const string TabKeys = "按键配置";
        public const string TabAutoDisablePrograms = "自动禁用程序";
        public const string TabOtherSettings = "其他设置";
        public const string TabAbout = "关于";

        // ---- 主界面：顶部区域 ----
        public const string EnableCheckbox = "启用";
        public const string GlobalChatterThresholdLabel = "全局连击阈值：";
        // 注意：此控件位于 (131,66)，右侧 (214,67) 是「全局连击阈值：」标签，文案不能过长，否则会重叠
        public const string StartInTrayCheckbox = "启动到托盘";
        public const string StartWithWindowsCheckbox = "开机启动";

        // ---- 主界面：托盘菜单 ----
        public const string TrayShowInterface = "显示界面";
        public const string TrayForceExit = "强制退出";

        // ---- 表格列头 ----
        public const string ColumnTime = "时间";
        public const string ColumnKey = "按键";
        public const string ColumnChatterDelay = "连击延迟 (毫秒)";
        public const string ColumnConfigure = "配置";
        public const string ColumnCount = "次数";
        public const string ColumnChatter = "连击";
        public const string ColumnRate = "比例";
        public const string ColumnChatterThreshold = "连击阈值";
        public const string ColumnRemove = "删除";

        // ---- 表格内的操作提示文本 ----
        public const string CellConfigure = "[配置]";
        public const string CellRemove = "[删除]";

        // ---- 按键配置页 ----
        public const string AddKeyButton = "添加按键";

        // ---- 自动禁用程序页 ----
        public const string AutoDisableOnFullscreenCheckbox = "全屏时自动禁用";
        public const string DisableOnlyIfFocusedCheckbox = "仅在获得焦点时禁用";
        public const string AddProgramToListButton = "添加到列表";
        public const string RemoveFromListButton = "从列表移除";
        public const string AddProgramPlaceholder = "程序名";

        // ---- 其他设置页 ----
        public const string SavePersistentStatsCheckbox = "保存统计数据";
        public const string SaveChatterLogCheckbox = "保存连击日志";
        public const string ExcludeInjectedCheckbox = "排除注入事件";
        public const string OtherKeysResetTimeoutCheckbox = "其他按键重置计时";
        public const string MeasureFromLabel = "计时起点：";
        public const string MeasureFromPress = "按下";
        public const string MeasureFromRelease = "松开";

        /// <summary>
        /// 与 MeasureFromComboBox 的下拉项一一对应（下标顺序固定）。
        /// 配置文件中仍然写入 Press/Release，绝不随界面语言变化。
        /// </summary>
        public static readonly KeyBlocker.MeasureFrom[] MeasureFromModes = new KeyBlocker.MeasureFrom[]
        {
            KeyBlocker.MeasureFrom.Press, KeyBlocker.MeasureFrom.Release
        };

        // ---- 关于页 ----
        public const string AboutCreatedBy = "作者：Alex \"mcmonkey\" Goodwin 与 Frenetic LLC";
        public const string AboutCopyright = "版权所有 (C) 2019-2026，保留所有权利。";
        public const string AboutLicense = "依据 MIT 许可证条款向公众开放。";
        public const string AboutMoreInfo = "许可证、源代码及更多信息见 GitHub";

        // ---- 主界面运行时提示 ----
        public const string ErrorTitle = AppName;
        public const string GridErrorConfigureKeys = "错误：按键配置表格数据异常，键名无效！";
        public const string GridErrorChatterLog = "错误：连击日志表格数据异常，键名无效！";
        public const string DuplicateProcessTitle = "检测到重复进程";
        public const string FailedTitle = "操作失败";
        public const string FailedToCloseOtherProcesses = "无法关闭其他进程。仍要继续吗？\n是 = 运行重复实例\n否 = 关闭";

        /// <summary>
        /// 生成「检测到重复进程」对话框正文。
        /// </summary>
        public static string DuplicateProcessMessage(string processName, int processId)
        {
            return $"进程 '{processName}'（PID={processId}）已在运行。\n是否关闭它？\n是 = 关闭其他进程\n否 = 允许重复运行\n取消 = 关闭本窗口。";
        }

        // ---- 自动禁用提示 ----
        public const string AutoDisableReasonFullscreen = "检测到全屏应用";
        public const string AutoDisableReasonNone = "无";

        /// <summary>
        /// 生成「因某程序正在运行而自动禁用」的原因文本。
        /// </summary>
        public static string AutoDisableReasonOpenProcess(string processName)
        {
            return $"程序 {processName} 正在运行";
        }

        /// <summary>
        /// 生成自动禁用提示文本，显示在启用复选框下方。
        /// </summary>
        public static string AutoDisabledNotice(string reason)
        {
            return $"（已自动禁用：{reason}）";
        }

        // ---- 开机启动快捷方式说明 ----
        public const string StartupShortcutDescription = "登录时自动启动" + AppName;

        // ---- 等待输入窗口 ----
        public const string NeedInputMessage = "请按下任意按键，所按的按键将被添加（已在列表中的会被忽略）。\r\n\r\n也可以从下面的特殊按键列表中选择：\r\n";
        public const string CancelButton = "取消";

        /// <summary>
        /// 特殊按键下拉框的显示文本，顺序必须与 <see cref="AlternateInputKeys"/> 严格一致。
        /// </summary>
        public static readonly string[] AlternateInputNames = new string[]
        {
            "回车 Enter", "制表符 Tab", "Esc", "左 Ctrl", "右 Ctrl", "左 Alt", "右 Alt",
            "左 Shift", "右 Shift", "左 Win", "右 Win", "鼠标左键", "鼠标右键", "鼠标中键 (M3)",
            "鼠标滚轮滚动", "鼠标侧键前进 (M4)", "鼠标侧键后退 (M5)",
            "上方向键", "下方向键", "右方向键", "左方向键"
        };

        /// <summary>
        /// 与 <see cref="AlternateInputNames"/> 一一对应的按键值。
        /// </summary>
        public static readonly Keys[] AlternateInputKeys = new Keys[]
        {
            Keys.Enter, Keys.Tab, Keys.Escape, Keys.LControlKey, Keys.RControlKey, Keys.LMenu, Keys.RMenu,
            Keys.LShiftKey, Keys.RShiftKey, Keys.LWin, Keys.RWin,
            KeysHelper.KEY_MOUSE_LEFT, KeysHelper.KEY_MOUSE_RIGHT, KeysHelper.KEY_MOUSE_MIDDLE,
            KeysHelper.KEY_WHEEL_CHANGE, KeysHelper.KEY_MOUSE_FORWARD, KeysHelper.KEY_MOUSE_BACKWARD,
            Keys.Up, Keys.Down, Keys.Right, Keys.Left
        };

        // ---- 按键配置窗口 ----
        public const string NewThresholdLabel = "新的连击阈值（毫秒）：";
        public const string DoneButton = "完成";

        /// <summary>
        /// 生成「配置按键：X」标题文本。
        /// </summary>
        public static string ConfigureKeyTitle(string keyName)
        {
            return $"配置按键：{keyName}";
        }

        /// <summary>
        /// 生成「全局默认：X」文本。
        /// </summary>
        public static string GlobalDefaultLabel(uint value)
        {
            return $"全局默认：{value}";
        }

        /// <summary>
        /// 生成「原值：X」文本。
        /// </summary>
        public static string WasLabel(uint value)
        {
            return $"原值：{value}";
        }

        // ---- 配置 / 统计数据文件错误提示 ----
        public const string ConfigLoadFailedTitle = "配置加载失败";
        public const string ConfigErrorTitle = "配置错误";
        public const string StatsLoadFailedTitle = "统计数据加载失败";
        public const string StatsSaveFailedTitle = "统计数据保存失败";
        public const string StatsSaveError = "无法保存统计数据文件：数据目录是否无效，或 CSV 文件仍被其他程序占用？\n请解除占用后按“确定”重试。";

        /// <summary>
        /// 生成配置项应用失败的错误文本。
        /// </summary>
        public static string ConfigApplyError(string line, Exception ex)
        {
            return $"无法应用配置项：{line}：\n{ex}";
        }

        /// <summary>
        /// 生成「配置项指定了无效按键」错误文本。
        /// </summary>
        public static string ConfigInvalidKey(string setting)
        {
            return $"配置文件中的配置项 '{setting}' 指定了无效的按键。";
        }

        /// <summary>
        /// 生成统计数据加载失败的错误文本。
        /// </summary>
        public static string StatsLoadError(Exception ex)
        {
            return $"无法加载统计数据文件 - 删除 'blocker_stats.csv' 可跳过此错误：\n{ex}";
        }
    }
}