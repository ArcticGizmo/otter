namespace Otter;

/// <summary>
/// A Slack-style rendering of a status: the emoji's thumbnail (when the catalogue has an image for it)
/// followed by the status text. Shared by the Slack Status page and <see cref="StatusDialog"/> so the
/// saved status and the one being edited always look the same.
/// </summary>
sealed class StatusPreview : FlowLayoutPanel
{
    readonly EmojiStore _store;
    readonly PictureBox _emoji;
    readonly Label      _text;

    string _emojiCode  = "";
    string _statusText = "";

    public StatusPreview(EmojiStore store, Color background)
    {
        _store = store;

        FlowDirection = FlowDirection.LeftToRight;
        WrapContents  = false;
        AutoSize      = true;
        AutoSizeMode  = AutoSizeMode.GrowAndShrink;
        BackColor     = background;
        Margin        = new Padding(0);

        _emoji = new PictureBox
        {
            Size     = new Size(20, 20),
            SizeMode = PictureBoxSizeMode.Zoom,
            Margin   = new Padding(0, 0, 6, 0),
            Visible  = false,
        };
        _text = new Label
        {
            AutoSize  = true,
            ForeColor = Theme.Fg,
            BackColor = background,
            Font      = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point),
            Margin    = new Padding(0),
            Padding   = new Padding(0, 2, 0, 0),
        };
        Controls.Add(_emoji);
        Controls.Add(_text);

        // A thumbnail can arrive after the status is set; re-render once it lands.
        _store.Updated += OnStoreUpdated;
    }

    /// <summary>Wraps the text so the whole preview stays within <paramref name="width"/>.</summary>
    public void SetMaxWidth(int width) =>
        _text.MaximumSize = new Size(Math.Max(40, width - _emoji.Width - _emoji.Margin.Horizontal), 0);

    public void SetStatus(string emoji, string text)
    {
        _emojiCode  = emoji.Trim();
        _statusText = text.Trim();
        Render();
    }

    // The preview on a page that hasn't been shown yet has no window handle, but it must still pick up
    // the image, or it stays on the raw :code: until something else re-renders it.
    void OnStoreUpdated()
    {
        if (InvokeRequired) BeginInvoke(Render);
        else Render();
    }

    void Render()
    {
        // With a thumbnail the raw :code: is redundant, so only the text shows beside it; without one,
        // fall back to the literal code so the user can still see which emoji is set.
        Image? img = _emojiCode.Length == 0 ? null : _store.GetImageCached(_emojiCode);
        _emoji.Image   = img;
        _emoji.Visible = img is not null;

        if (_emojiCode.Length == 0 && _statusText.Length == 0)
            _text.Text = "(no status)";
        else if (img is not null)
            _text.Text = _statusText.Length > 0 ? _statusText : "(no status text)";
        else
            _text.Text = $"{_emojiCode}  {_statusText}".Trim();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _store.Updated -= OnStoreUpdated;
        base.Dispose(disposing);
    }
}

/// <summary>
/// Edits the call status in isolation from the live settings: nothing is applied until Save, and Save
/// only lights up once the status actually differs from what's set, so a change is always deliberate
/// and visible. Read <see cref="StatusEmoji"/> and <see cref="StatusText"/> after an OK result.
/// </summary>
sealed class StatusDialog : Form
{
    const int Pad        = 18;
    const int EmojiWidth = 150;
    const int Gap        = 10;

    readonly string _originalEmoji;
    readonly string _originalText;

    readonly TextBox           _emojiBox;
    readonly TextBox           _textBox;
    readonly StatusPreview     _preview;
    readonly Button            _saveBtn;
    readonly EmojiAutocomplete _autocomplete;

    public string StatusEmoji => _emojiBox.Text.Trim();
    public string StatusText  => _textBox.Text.Trim();

    public StatusDialog(EmojiStore store, string emoji, string text)
    {
        _originalEmoji = emoji.Trim();
        _originalText  = text.Trim();

        Text            = "Edit call status";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        ShowInTaskbar   = false;
        StartPosition   = FormStartPosition.CenterParent;
        BackColor       = Theme.FormBg;
        ForeColor       = Theme.Fg;
        Font            = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        ClientSize      = new Size(460, 300);

        int contentW = ClientSize.Width - Pad * 2;
        int textLeft = Pad + EmojiWidth + Gap;
        int y = Pad;

        // Emoji and text share a row, as in Slack's own status dialog.
        var emojiCap = Ui.FieldCaption("Emoji");
        emojiCap.Location = new Point(Pad, y);
        var textCap = Ui.FieldCaption("Status text");
        textCap.Location = new Point(textLeft, y);
        y += 20;

        _emojiBox = Ui.MakeTextBox(_originalEmoji);
        _emojiBox.Bounds = new Rectangle(Pad, y, EmojiWidth, _emojiBox.Height);
        _textBox = Ui.MakeTextBox(_originalText);
        _textBox.Bounds = new Rectangle(textLeft, y, ClientSize.Width - Pad - textLeft, _textBox.Height);
        _textBox.MaxLength = 100;   // Slack rejects longer status text
        y += _emojiBox.Height + 6;

        var hint = Ui.FieldCaption("Type ':' to search emoji, e.g. :phone:");
        hint.Location = new Point(Pad, y);
        y += 32;

        var previewCap = Ui.FieldCaption("Preview");
        previewCap.Location = new Point(Pad, y);
        y += 20;

        var previewCard = new Panel
        {
            Bounds    = new Rectangle(Pad, y, contentW, 38),
            BackColor = Theme.CodeBg,
        };
        _preview = new StatusPreview(store, Theme.CodeBg) { Location = new Point(10, 8) };
        _preview.SetMaxWidth(contentW - 20);
        _preview.Resize += (_, _) => previewCard.Height = Math.Max(38, _preview.Height + 16);
        previewCard.Controls.Add(_preview);

        _saveBtn = Ui.MakeButton("Save");
        _saveBtn.DialogResult = DialogResult.OK;
        _saveBtn.Margin = new Padding(0);
        var cancelBtn = Ui.MakeButton("Cancel");
        cancelBtn.DialogResult = DialogResult.Cancel;

        // Buttons are AutoSize, so their size is only known once added; anchor them bottom-right.
        Controls.AddRange([emojiCap, textCap, _emojiBox, _textBox, hint, previewCap, previewCard, cancelBtn, _saveBtn]);
        _saveBtn.Location  = new Point(ClientSize.Width - Pad - _saveBtn.Width, ClientSize.Height - Pad - _saveBtn.Height);
        cancelBtn.Location = new Point(_saveBtn.Left - 8 - cancelBtn.Width, _saveBtn.Top);

        AcceptButton = _saveBtn;
        CancelButton = cancelBtn;

        _autocomplete = new EmojiAutocomplete(_emojiBox, store);
        _emojiBox.TextChanged += (_, _) => OnEdited();
        _textBox.TextChanged  += (_, _) => OnEdited();

        ActiveControl = _textBox;
        OnEdited();
    }

    void OnEdited()
    {
        _preview.SetStatus(_emojiBox.Text, _textBox.Text);

        bool changed = StatusEmoji != _originalEmoji || StatusText != _originalText;
        _saveBtn.Enabled = changed;

        // A flat button keeps its BackColor when disabled, so swap the primary styling off with it.
        _saveBtn.BackColor = changed ? Theme.Accent : Theme.ButtonBg;
        _saveBtn.ForeColor = changed ? Theme.FormBg : Theme.Muted;
        _saveBtn.FlatAppearance.BorderColor        = changed ? Theme.Accent : Theme.Border;
        _saveBtn.FlatAppearance.MouseOverBackColor = changed ? Theme.AccentHover : Theme.ButtonHover;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        NativeMethods.UseDarkTitleBar(Handle);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _autocomplete.Dispose();
        base.Dispose(disposing);
    }
}
