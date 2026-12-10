#nullable enable
namespace VZXESP;

partial class MainForm
{
    private System.ComponentModel.IContainer? components;
    private Panel sidebar = null!;
    private Panel sidebarBorder = null!;
    private Panel logoDot = null!;
    private Label logoLabel = null!;
    private Label logoSub = null!;
    private NavItem navInicio = null!;
    private NavItem navAimbot = null!;
    private NavItem navVisual = null!;
    private NavItem navAjustes = null!;
    private Label sidebarFooter = null!;
    private Panel header = null!;
    private Label headerLabel = null!;
    private NeonButton minButton = null!;
    private NeonButton closeButton = null!;
    private ParticlePanel content = null!;
    private TransparentPanel secInicio = null!;
    private TransparentPanel secAimbot = null!;
    private TransparentPanel secVisual = null!;
    private TransparentPanel secAjustes = null!;
    private NeonButton connectButton = null!;
    private Label statusLabel = null!;
    private Label profileLabel = null!;
    private CheckBox boxCheck = null!;
    private CheckBox lineCheck = null!;
    private CheckBox nameCheck = null!;
    private CheckBox healthCheck = null!;
    private CheckBox skeletonCheck = null!;
    private CheckBox distanceCheck = null!;
    private CheckBox legitCheck = null!;
    private CheckBox fovToggle = null!;
    private Swatch boxColorButton = null!;
    private Swatch lineColorButton = null!;
    private Swatch nameColorButton = null!;
    private Swatch skeletonColorButton = null!;
    private Swatch distanceColorButton = null!;
    private ArrowSelector regionSelector = null!;
    private NeonSlider fovSlider = null!;
    private FovPreview fovPreview = null!;
    private Label fovValue = null!;
    private ComboBox aimRegionCombo = null!;
    private Label creditsLabel = null!;
    private LinkLabel discordLink = null!;
    private LinkLabel youTubeLink = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        sidebar = new Panel();
        sidebarBorder = new Panel();
        logoDot = new Panel();
        logoLabel = new Label();
        logoSub = new Label();
        navInicio = new NavItem();
        navAimbot = new NavItem();
        navVisual = new NavItem();
        navAjustes = new NavItem();
        sidebarFooter = new Label();
        header = new Panel();
        headerLabel = new Label();
        minButton = new NeonButton();
        closeButton = new NeonButton();
        content = new ParticlePanel();
        secInicio = new TransparentPanel();
        secAimbot = new TransparentPanel();
        secVisual = new TransparentPanel();
        secAjustes = new TransparentPanel();
        connectButton = new NeonButton();
        statusLabel = new Label();
        profileLabel = new Label();
        boxCheck = new ToggleSwitch();
        lineCheck = new ToggleSwitch();
        nameCheck = new ToggleSwitch();
        healthCheck = new ToggleSwitch();
        skeletonCheck = new ToggleSwitch();
        distanceCheck = new ToggleSwitch();
        legitCheck = new ToggleSwitch();
        fovToggle = new ToggleSwitch();
        boxColorButton = new Swatch();
        lineColorButton = new Swatch();
        nameColorButton = new Swatch();
        skeletonColorButton = new Swatch();
        distanceColorButton = new Swatch();
        regionSelector = new ArrowSelector();
        fovSlider = new NeonSlider();
        fovPreview = new FovPreview();
        fovValue = new Label();
        aimRegionCombo = new ComboBox();
        creditsLabel = new Label();
        discordLink = new LinkLabel();
        youTubeLink = new LinkLabel();

        SuspendLayout();

        // ── SIDEBAR ────────────────────────────────────────────────
        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 196;
        sidebar.BackColor = Theme.Panel;

        sidebarBorder.Dock = DockStyle.Right;
        sidebarBorder.Width = 1;
        sidebarBorder.BackColor = Color.FromArgb(42, 0, 0);

        logoDot.Location = new Point(20, 24);
        logoDot.Size = new Size(8, 8);
        logoDot.BackColor = Theme.Accent;

        logoLabel.AutoSize = true;
        logoLabel.Location = new Point(34, 12);
        logoLabel.Font = Theme.Title(17f);
        logoLabel.ForeColor = Theme.Accent;
        logoLabel.Text = "MR";

        logoSub.AutoSize = true;
        logoSub.Location = new Point(20, 44);
        logoSub.Font = Theme.Mono(7.5f);
        logoSub.ForeColor = Theme.Muted;
        logoSub.Text = "BY MR  ›:)  Suscríbete :)";

        navInicio.Text = "INICIO";
        navInicio.Location = new Point(10, 88);
        navInicio.Width = 176;
        navInicio.Click += (_, _) => ShowSection(secInicio, navInicio);

        navAimbot.Text = "AIMBOT";
        navAimbot.Location = new Point(10, 134);
        navAimbot.Width = 176;
        navAimbot.Click += (_, _) => ShowSection(secAimbot, navAimbot);

        navVisual.Text = "VISUAL";
        navVisual.Location = new Point(10, 180);
        navVisual.Width = 176;
        navVisual.Click += (_, _) => ShowSection(secVisual, navVisual);

        navAjustes.Text = "AJUSTES";
        navAjustes.Location = new Point(10, 226);
        navAjustes.Width = 176;
        navAjustes.Click += (_, _) => ShowSection(secAjustes, navAjustes);

        sidebarFooter.AutoSize = true;
        sidebarFooter.Location = new Point(20, 596);
        sidebarFooter.Font = Theme.Mono(7f);
        sidebarFooter.ForeColor = Color.FromArgb(70, 70, 76);
        sidebarFooter.Text = "V8A · ARM64 · FF 1.132.1";

        sidebar.Controls.Add(logoDot);
        sidebar.Controls.Add(logoLabel);
        sidebar.Controls.Add(logoSub);
        sidebar.Controls.Add(navInicio);
        sidebar.Controls.Add(navAimbot);
        sidebar.Controls.Add(navVisual);
        sidebar.Controls.Add(navAjustes);
        sidebar.Controls.Add(sidebarFooter);
        sidebar.Controls.Add(sidebarBorder);
        sidebar.MouseDown += Header_MouseDown;
        sidebar.MouseMove += Header_MouseMove;
        sidebar.MouseUp += Header_MouseUp;
        logoLabel.MouseDown += Header_MouseDown;
        logoLabel.MouseMove += Header_MouseMove;
        logoLabel.MouseUp += Header_MouseUp;

        // ── HEADER ─────────────────────────────────────────────────
        header.Dock = DockStyle.Top;
        header.Height = 40;
        header.BackColor = Theme.Panel;
        header.MouseDown += Header_MouseDown;
        header.MouseMove += Header_MouseMove;
        header.MouseUp += Header_MouseUp;

        headerLabel.AutoSize = true;
        headerLabel.Location = new Point(22, 13);
        headerLabel.Font = Theme.Mono(8f);
        headerLabel.ForeColor = Color.FromArgb(90, 90, 96);
        headerLabel.Text = "MR · PANEL DE CONTROL";

        minButton.Size = new Size(30, 24);
        minButton.Location = new Point(605, 8);
        minButton.Outline = true;
        minButton.Font = Theme.Body(9f, FontStyle.Bold);
        minButton.Text = "–";
        minButton.Click += MinButton_Click;

        closeButton.Size = new Size(30, 24);
        closeButton.Location = new Point(643, 8);
        closeButton.Outline = true;
        closeButton.Font = Theme.Body(9f, FontStyle.Bold);
        closeButton.Text = "X";
        closeButton.Click += CloseButton_Click;

        header.Controls.Add(headerLabel);
        header.Controls.Add(minButton);
        header.Controls.Add(closeButton);

        // ── CONTENIDO ──────────────────────────────────────────────
        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(24, 12, 24, 16);

        secInicio.Dock = DockStyle.Fill;
        secAimbot.Dock = DockStyle.Fill;
        secVisual.Dock = DockStyle.Fill;
        secAjustes.Dock = DockStyle.Fill;
        secInicio.Visible = false;
        secAimbot.Visible = true;
        secVisual.Visible = false;
        secAjustes.Visible = false;

        BuildInicio();
        BuildAimbot();
        BuildVisual();
        BuildAjustes();

        content.Controls.Add(secInicio);
        content.Controls.Add(secAimbot);
        content.Controls.Add(secVisual);
        content.Controls.Add(secAjustes);

        Controls.Add(content);
        Controls.Add(header);
        Controls.Add(sidebar);

        AutoScaleDimensions = new SizeF(7, 15);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Theme.Bg;
        ClientSize = new Size(880, 640);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        TopMost = true;
        Font = Theme.Body(9f);
        ForeColor = Theme.Text;
        Name = "MainForm";
        Text = "MR";
        FormClosing += MainForm_FormClosing;
        Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(58, 0, 0));
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        };

        ResumeLayout(false);
        PerformLayout();
    }

    private void SectionTitle(Control parent, string title, string sub)
    {
        var t = new Label
        {
            AutoSize = true,
            Location = new Point(0, 0),
            Font = Theme.Title(15f),
            ForeColor = Theme.Accent,
            Text = title
        };
        var line = new Panel { Location = new Point(0, 26), Size = new Size(120, 2), BackColor = Theme.Accent };
        var s = new Label
        {
            AutoSize = true,
            Location = new Point(0, 33),
            Font = Theme.Body(8.5f),
            ForeColor = Theme.Muted,
            Text = sub
        };
        parent.Controls.Add(t);
        parent.Controls.Add(line);
        parent.Controls.Add(s);
    }

    private NeonCard Row(Control parent, int x, int y, int w, int h, string title, string sub)
    {
        var card = new NeonCard { Location = new Point(x, y), Size = new Size(w, h) };
        card.Controls.Add(new Label
        {
            AutoSize = true,
            Location = new Point(16, h > 56 ? 12 : 10),
            Font = Theme.Body(9.5f, FontStyle.Bold),
            ForeColor = Theme.Text,
            Text = title
        });
        if (sub.Length > 0)
            card.Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(16, (h > 56 ? 12 : 10) + 18),
                Font = Theme.Body(7.8f),
                ForeColor = Theme.Muted,
                Text = sub
            });
        parent.Controls.Add(card);
        return card;
    }

    private void BuildInicio()
    {
        SectionTitle(secInicio, "INICIO", "Conexión con BlueStacks");

        var card = Row(secInicio, 0, 56, 600, 66, "Estado de conexión", "Abre Free Fire en BlueStacks y entra a una partida");
        connectButton.Size = new Size(190, 34);
        connectButton.Location = new Point(392, 16);
        connectButton.Text = "CONECTAR";
        connectButton.Click += ConnectButton_Click;
        card.Controls.Add(connectButton);

        var st = Row(secInicio, 0, 130, 600, 96, "Registro", "Lecturas del proceso y del ajuste");
        statusLabel.Location = new Point(16, 34);
        statusLabel.Size = new Size(568, 52);
        statusLabel.Font = Theme.Mono(8f);
        statusLabel.ForeColor = Theme.Muted;
        statusLabel.Text = "Desconectado.";
        st.Controls.Add(statusLabel);

        var info = Row(secInicio, 0, 234, 600, 118, "Cómo usar", "");
        info.Controls.Add(new Label
        {
            Location = new Point(16, 30),
            Size = new Size(568, 78),
            Font = Theme.Mono(8f),
            ForeColor = Color.FromArgb(120, 120, 126),
            Text = "1. Abre Free Fire 1.132.1 V8A en BlueStacks.\r\n" +
                   "2. Pulsa CONECTAR y espera el estado activo.\r\n" +
                   "3. Activa las ESP en VISUAL y el aimbot en AIMBOT.\r\n" +
                   "4. El overlay se oculta solo cuando este menú tiene foco."
        });
    }

    private void BuildAimbot()
    {
        SectionTitle(secAimbot, "AIMBOT", "Interruptor y región de disparo");

        var tag = new Label
        {
            AutoSize = true,
            Location = new Point(0, 52),
            Font = Theme.Body(8f, FontStyle.Bold),
            ForeColor = Theme.AccentSoft,
            Text = "AIMBOT"
        };
        secAimbot.Controls.Add(tag);

        var c1 = Row(secAimbot, 0, 68, 600, 62, "Aimbot", "Se activa y desactiva solo con este interruptor");
        legitCheck.Location = new Point(536, 20);
        legitCheck.Enabled = false;
        legitCheck.CheckedChanged += OptionsChanged;
        c1.Controls.Add(legitCheck);

        var c2 = Row(secAimbot, 0, 138, 600, 62, "Región", "Zona del cuerpo a la que dispara");
        regionSelector.Items = new[] { "Hombro izq. (original)", "Cabeza", "Cuello", "Hombro der." };
        regionSelector.SelectedIndex = 0;
        regionSelector.Size = new Size(230, 30);
        regionSelector.Location = new Point(354, 16);
        regionSelector.SelectedIndexChanged += (_, e) =>
        {
            aimRegionCombo.SelectedIndex = regionSelector.SelectedIndex;
            OptionsChanged(regionSelector, e);
        };
        c2.Controls.Add(regionSelector);

        aimRegionCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        aimRegionCombo.Items.AddRange(new object[] { "Ombro esquerdo (original)", "Cabeza", "Pescoço", "Ombro direito" });
        aimRegionCombo.SelectedIndex = 0;
        aimRegionCombo.SelectedIndexChanged += OptionsChanged;
        aimRegionCombo.Visible = false;
        aimRegionCombo.Size = new Size(1, 1);
        c2.Controls.Add(aimRegionCombo);

        var c3 = Row(secAimbot, 0, 208, 600, 78, "FOV (px)", "Radio del campo de visión");
        fovValue.AutoSize = true;
        fovValue.Location = new Point(520, 14);
        fovValue.Font = Theme.Mono(8f);
        fovValue.ForeColor = Theme.AccentSoft;
        fovValue.Text = "250 px";
        fovSlider.Size = new Size(552, 24);
        fovSlider.Location = new Point(16, 44);
        fovSlider.Value = 250;
        fovSlider.ValueChanged += FovChanged;
        c3.Controls.Add(fovValue);
        c3.Controls.Add(fovSlider);

        var c4 = Row(secAimbot, 0, 294, 600, 150, "Preview FOV", "Círculo sólido (línea continua)");
        fovPreview.Size = new Size(568, 76);
        fovPreview.Location = new Point(16, 34);
        fovPreview.Value = 250;
        fovToggle.Location = new Point(536, 118);
        fovToggle.CheckedChanged += FovChanged;
        c4.Controls.Add(fovPreview);
        c4.Controls.Add(new Label
        {
            AutoSize = true,
            Location = new Point(16, 120),
            Font = Theme.Body(9f, FontStyle.Bold),
            ForeColor = Theme.Text,
            Text = "Mostrar círculo FOV"
        });
        c4.Controls.Add(fovToggle);
    }

    private void BuildVisual()
    {
        SectionTitle(secVisual, "VISUAL", "Colores y ESP del overlay");

        var pal = Row(secVisual, 0, 56, 600, 128, "Paleta de colores", "Clic en un color para cambiarlo");
        StyleSwatch(boxColorButton, "Box", new Point(16, 48));
        StyleSwatch(lineColorButton, "Línea", new Point(134, 48));
        StyleSwatch(nameColorButton, "Name", new Point(252, 48));
        StyleSwatch(skeletonColorButton, "Skeleton", new Point(370, 48));
        StyleSwatch(distanceColorButton, "Distance", new Point(488, 48));
        pal.Controls.Add(new Label
        {
            AutoSize = true,
            Location = new Point(16, 88),
            Font = Theme.Mono(7.5f),
            ForeColor = Color.FromArgb(96, 96, 102),
            Text = "Cada elemento se cambia por separado. Health conserva el degradado."
        });

        AddEsp(secVisual, 0, 194, "ESP Box", boxCheck);
        AddEsp(secVisual, 200, 194, "ESP Línea", lineCheck);
        AddEsp(secVisual, 400, 194, "ESP Name", nameCheck);
        AddEsp(secVisual, 0, 266, "ESP Health", healthCheck);
        AddEsp(secVisual, 200, 266, "ESP Skeleton", skeletonCheck);
        AddEsp(secVisual, 400, 266, "ESP Distance", distanceCheck);
    }

    private void AddEsp(Control parent, int x, int y, string text, CheckBox toggle)
    {
        var card = new NeonCard { Location = new Point(x, y), Size = new Size(190, 66) };
        card.Controls.Add(new Label
        {
            AutoSize = true,
            Location = new Point(14, 12),
            Font = Theme.Body(9f, FontStyle.Bold),
            ForeColor = Theme.Text,
            Text = text
        });
        toggle.Location = new Point(126, 34);
        toggle.Checked = true;
        toggle.CheckedChanged += OptionsChanged;
        card.Controls.Add(toggle);
        parent.Controls.Add(card);
    }

    private void StyleSwatch(Swatch button, string text, Point location)
    {
        button.Location = location;
        button.Size = new Size(104, 30);
        button.Text = text;
        button.Tag = text switch { "Línea" => "Linha", _ => text };
        button.Click += ColorButton_Click;
    }

    private void BuildAjustes()
    {
        SectionTitle(secAjustes, "AJUSTES", "Perfil del juego y créditos");

        var p = Row(secAjustes, 0, 56, 600, 76, "Perfil", "Firmware y arquitectura detectados");
        profileLabel.AutoSize = true;
        profileLabel.Location = new Point(16, 44);
        profileLabel.Font = Theme.Mono(8f);
        profileLabel.ForeColor = Theme.AccentSoft;
        profileLabel.Text = "V8A / ARM64 · Free Fire 1.132.1";
        p.Controls.Add(profileLabel);

        var c = Row(secAjustes, 0, 140, 600, 96, "Créditos", "Comunidad y contenido de la base");
        creditsLabel.AutoSize = true;
        creditsLabel.Location = new Point(16, 44);
        creditsLabel.Font = Theme.Body(8f);
        creditsLabel.ForeColor = Theme.Muted;
        creditsLabel.Text = "MR · base VZX";
        discordLink.AutoSize = true;
        discordLink.Location = new Point(16, 64);
        discordLink.Font = Theme.Body(8f);
        discordLink.LinkColor = Theme.AccentSoft;
        discordLink.LinkBehavior = LinkBehavior.HoverUnderline;
        discordLink.Text = "Discord · VZX";
        discordLink.LinkClicked += DiscordLink_LinkClicked;
        youTubeLink.AutoSize = true;
        youTubeLink.Location = new Point(140, 64);
        youTubeLink.Font = Theme.Body(8f);
        youTubeLink.LinkColor = Theme.AccentSoft;
        youTubeLink.LinkBehavior = LinkBehavior.HoverUnderline;
        youTubeLink.Text = "YouTube · @VzxCheats";
        youTubeLink.LinkClicked += YouTubeLink_LinkClicked;
        c.Controls.Add(creditsLabel);
        c.Controls.Add(discordLink);
        c.Controls.Add(youTubeLink);

        var n = Row(secAjustes, 0, 244, 600, 96, "Notas", "");
        n.Controls.Add(new Label
        {
            Location = new Point(16, 30),
            Size = new Size(568, 56),
            Font = Theme.Mono(8f),
            ForeColor = Color.FromArgb(120, 120, 126),
            Text = "El aimbot intercambia la referencia del hueso y restaura al desactivar.\r\n" +
                   "El perfil no es universal: V7A y otras versiones no están portadas."
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }
}