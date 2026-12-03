using System;
using System.Windows.Forms;

namespace KeyboardChatterBlocker
{
    /// <summary>
    /// 中文界面套用逻辑。Designer 文件保持英文原样（避免 VS 重新生成设计器代码时丢失翻译），
    /// 这里在窗体构造时统一覆盖为 <see cref="Lang"/> 中的中文文案。
    /// </summary>
    public partial class MainBlockerForm
    {
        /// <summary>
        /// 把主界面上的静态文案套用为中文。必须在 InitializeComponent() 之后调用。
        /// </summary>
        public void ApplyLocalization()
        {
            // 窗口与托盘
            Text = Lang.AppName;
            TrayIcon.Text = Lang.AppName;

            // 托盘菜单
            ContextMenuShowButton.Text = Lang.TrayShowInterface;
            ContextMenuExitButton.Text = Lang.TrayForceExit;

            // 顶部区域
            EnabledCheckbox.Text = Lang.EnableCheckbox;
            ChatterThresholdLabel.Text = Lang.GlobalChatterThresholdLabel;
            TrayIconCheckbox.Text = Lang.StartInTrayCheckbox;
            StartWithWindowsCheckbox.Text = Lang.StartWithWindowsCheckbox;

            // 选项卡标题
            ChatterLogTabPage.Text = Lang.TabChatterLog;
            StatsTabPage.Text = Lang.TabStats;
            KeysTabPage.Text = Lang.TabKeys;
            AutoDisableProgramsTabPage.Text = Lang.TabAutoDisablePrograms;
            otherSettingsTabPage.Text = Lang.TabOtherSettings;
            AboutTab.Text = Lang.TabAbout;

            // 连击日志表格列头
            Time.HeaderText = Lang.ColumnTime;
            Key.HeaderText = Lang.ColumnKey;
            ChatterDelay.HeaderText = Lang.ColumnChatterDelay;
            ChatterConfigure.HeaderText = Lang.ColumnConfigure;

            // 统计表格列头
            StatsKeyColumn.HeaderText = Lang.ColumnKey;
            StatsCountColumn.HeaderText = Lang.ColumnCount;
            StatsChatterColumn.HeaderText = Lang.ColumnChatter;
            StatsRateColumn.HeaderText = Lang.ColumnRate;

            // 按键配置表格列头
            ConfigureKeyColumn.HeaderText = Lang.ColumnKey;
            ConfigureThresholdColumn.HeaderText = Lang.ColumnChatterThreshold;
            RemoveColumn.HeaderText = Lang.ColumnRemove;

            // 按键配置页
            AddKeyButton.Text = Lang.AddKeyButton;

            // 自动禁用程序页
            AutoDisableOnFullscreenCheckbox.Text = Lang.AutoDisableOnFullscreenCheckbox;
            DisableOnFocusCheckbox.Text = Lang.DisableOnlyIfFocusedCheckbox;
            AddToListButton.Text = Lang.AddProgramToListButton;
            RemoveProgramButton.Text = Lang.RemoveFromListButton;
            AddProgramTextBox.Text = Lang.AddProgramPlaceholder;

            // 其他设置页
            SaveStatsCheckbox.Text = Lang.SavePersistentStatsCheckbox;
            SaveChatterLogCheckbox.Text = Lang.SaveChatterLogCheckbox;
            ExcludeInjectedCheckbox.Text = Lang.ExcludeInjectedCheckbox;
            OtherKeyResetsCheckbox.Text = Lang.OtherKeysResetTimeoutCheckbox;
            label1.Text = Lang.MeasureFromLabel;
            MeasureFromComboBox.Items.Clear();
            MeasureFromComboBox.Items.Add(Lang.MeasureFromPress);
            MeasureFromComboBox.Items.Add(Lang.MeasureFromRelease);
            // 实际选中项由 MainBlockerForm_Load 按 MeasureMode 回填，避免此处触发保存配置。

            // 关于页（AboutLinkLabel 保持 GitHub 链接不变）
            AboutLabel1.Text = Lang.AppName;
            AboutLabel2.Text = Lang.AboutCreatedBy;
            AboutLabel3.Text = Lang.AboutCopyright;
            AboutLavel4.Text = Lang.AboutLicense;
            AboutLabel5.Text = Lang.AboutMoreInfo;
        }
    }

    /// <summary>
    /// 等待输入窗口的中文文案套用。
    /// </summary>
    public partial class NeedInputForm
    {
        /// <summary>
        /// 把窗口静态文案与特殊按键下拉项套用为中文。必须在 InitializeComponent() 之后调用。
        /// </summary>
        public void ApplyLocalization()
        {
            Text = Lang.NeedInputTitle;
            MessageLabel.Text = Lang.NeedInputMessage;
            GUICancelButton.Text = Lang.CancelButton;
            AlternateInputsBox.Items.Clear();
            AlternateInputsBox.Items.AddRange(Lang.AlternateInputNames);
        }
    }

    /// <summary>
    /// 按键配置窗口的中文文案套用。
    /// </summary>
    public partial class KeyConfigurationForm
    {
        /// <summary>
        /// 把窗口静态文案套用为中文。必须在 InitializeComponent() 之后调用。
        /// </summary>
        public void ApplyLocalization()
        {
            Text = Lang.KeyConfigurationTitle;
            label1.Text = Lang.NewThresholdLabel;
            DoneButton.Text = Lang.DoneButton;
        }
    }
}