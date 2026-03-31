using BookManagerWinForms.Models;
using BookManagerWinForms.Services;
using System.Drawing;

namespace BookManagerWinForms;

public sealed class MainForm : Form
{
    private readonly BookApiClient _apiClient = new();
    private readonly BindingSource _bookBindingSource = new();

    private BookItem? _editingBook;
    private string? _selectedUploadImagePath;

    private readonly TextBox _txtKeyword = new() { PlaceholderText = "Nhap ten sach, tac gia...", Width = 260 };
    private readonly ComboBox _cboSearchCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly Button _btnSearch = new() { Text = "Tim kiem", AutoSize = true };
    private readonly Button _btnRefresh = new() { Text = "Tai lai", AutoSize = true };
    private readonly DataGridView _gridBooks = new();
    private readonly PictureBox _picPreview = new();
    private readonly Label _lblStatus = new()
    {
        AutoSize = true,
        ForeColor = Color.FromArgb(34, 87, 122),
        Text = "Hay chay BookAPI tai http://localhost:9999 truoc khi mo form."
    };

    private readonly Label _lblEditorMode = new()
    {
        AutoSize = true,
        ForeColor = Color.FromArgb(34, 87, 122),
        Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
        Text = "Che do hien tai: Them moi"
    };

    private readonly Label _lblSelectedBook = new()
    {
        AutoSize = true,
        ForeColor = Color.FromArgb(88, 94, 108),
        Text = "Chon mot dong ben trai de sua hoac xoa."
    };

    private readonly TextBox _txtTitle = new();
    private readonly TextBox _txtAuthor = new();
    private readonly NumericUpDown _numPrice = new()
    {
        DecimalPlaces = 0,
        Maximum = 1_000_000_000,
        ThousandsSeparator = true
    };
    private readonly NumericUpDown _numYear = new()
    {
        Minimum = 1000,
        Maximum = 3000,
        Value = 2024
    };
    private readonly NumericUpDown _numQuantity = new()
    {
        Minimum = 0,
        Maximum = 1_000_000,
        Value = 1
    };
    private readonly ComboBox _cboAddCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtDescription = new()
    {
        Multiline = true,
        Height = 90,
        ScrollBars = ScrollBars.Vertical
    };
    private readonly TextBox _txtImagePath = new()
    {
        ReadOnly = true,
        Width = 190,
        Cursor = Cursors.Hand
    };
    private readonly Button _btnBrowseImage = new()
    {
        Text = "Chon anh...",
        AutoSize = true,
        Width = 95
    };
    private readonly Button _btnAdd = new()
    {
        Text = "Them sach",
        Height = 42,
        Width = 120,
        BackColor = Color.FromArgb(34, 87, 122),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat
    };
    private readonly Button _btnUpdate = new()
    {
        Text = "Cap nhat",
        Height = 42,
        Width = 120,
        BackColor = Color.FromArgb(181, 124, 33),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Enabled = false
    };
    private readonly Button _btnDelete = new()
    {
        Text = "Xoa sach",
        Height = 42,
        Width = 120,
        BackColor = Color.FromArgb(161, 56, 56),
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Enabled = false
    };
    private readonly Button _btnClearForm = new()
    {
        Text = "Form moi",
        AutoSize = true
    };

    public MainForm()
    {
        Text = "Quan ly sach bang Windows Forms";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1200, 760);
        Width = 1280;
        Height = 800;
        BackColor = Color.FromArgb(245, 247, 250);

        BuildLayout();
        ConfigureGrid();
        WireEvents();
        ResetEditor(clearStatus: false);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await InitializeAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _apiClient.Dispose();
        }

        base.Dispose(disposing);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        root.Controls.Add(BuildSearchPanel(), 0, 0);
        root.Controls.Add(BuildEditorPanel(), 1, 0);

        Controls.Add(root);
    }

    private Control BuildSearchPanel()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(14)
        };
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 240));

        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight
        };
        header.Controls.Add(new Label
        {
            Text = "Tra cuu sach tu BookAPI",
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold)
        });

        var searchBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 12, 0, 12)
        };
        searchBar.Controls.Add(new Label { Text = "Tu khoa", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        searchBar.Controls.Add(_txtKeyword);
        searchBar.Controls.Add(new Label { Text = "The loai", AutoSize = true, Padding = new Padding(16, 8, 0, 0) });
        searchBar.Controls.Add(_cboSearchCategory);
        searchBar.Controls.Add(_btnSearch);
        searchBar.Controls.Add(_btnRefresh);

        var topPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            AutoSize = true
        };
        topPanel.Controls.Add(header, 0, 0);
        topPanel.Controls.Add(searchBar, 0, 1);
        topPanel.Controls.Add(_lblStatus, 0, 2);

        var previewContainer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        previewContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        previewContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _picPreview.Dock = DockStyle.Fill;
        _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        _picPreview.BorderStyle = BorderStyle.FixedSingle;
        _picPreview.BackColor = Color.FromArgb(249, 251, 252);

        var previewNote = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Xem nhanh anh bia cua dong sach dang chon.\r\n\r\nKhi ban chon mot dong trong bang, thong tin se duoc nap len form ben phai de sua hoac xoa.",
            Font = new Font("Segoe UI", 10F),
            Padding = new Padding(12, 8, 0, 0)
        };

        previewContainer.Controls.Add(_picPreview, 0, 0);
        previewContainer.Controls.Add(previewNote, 1, 0);

        container.Controls.Add(topPanel, 0, 0);
        container.Controls.Add(_gridBooks, 0, 1);
        container.Controls.Add(previewContainer, 0, 2);

        return container;
    }

    private Control BuildEditorPanel()
    {
        var container = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            AutoScroll = true
        };

        var titleLabel = new Label
        {
            Text = "Them, sua, xoa sach",
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold)
        };

        var apiLabel = new Label
        {
            Text = "Windows Forms goi truc tiep Web API tai http://localhost:9999",
            AutoSize = true,
            Margin = new Padding(0, 8, 0, 14)
        };

        var formTable = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            AutoSize = true
        };
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        formTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        ConfigureInputControl(_txtTitle);
        ConfigureInputControl(_txtAuthor);
        ConfigureInputControl(_txtDescription);
        ConfigureInputControl(_txtImagePath);

        _cboAddCategory.Width = 260;
        _numPrice.Width = 260;
        _numYear.Width = 260;
        _numQuantity.Width = 260;

        AddFormRow(formTable, 0, "Ten sach", _txtTitle);
        AddFormRow(formTable, 1, "Tac gia", _txtAuthor);
        AddFormRow(formTable, 2, "Gia", _numPrice);
        AddFormRow(formTable, 3, "Nam XB", _numYear);
        AddFormRow(formTable, 4, "So luong", _numQuantity);
        AddFormRow(formTable, 5, "The loai", _cboAddCategory);

        var imagePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 0, 0, 10)
        };
        imagePanel.Controls.Add(_txtImagePath);
        imagePanel.Controls.Add(_btnBrowseImage);
        AddFormRow(formTable, 6, "Anh bia", imagePanel);
        AddFormRow(formTable, 7, "Mo ta", _txtDescription);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true
        };
        buttonPanel.Controls.Add(_btnAdd);
        buttonPanel.Controls.Add(_btnUpdate);
        buttonPanel.Controls.Add(_btnDelete);
        buttonPanel.Controls.Add(_btnClearForm);
        formTable.Controls.Add(buttonPanel, 1, 8);

        var noteLabel = new Label
        {
            Text = "Anh bia se duoc luu trong Content/ImageBooks cua BookAPI. De sua/xoa, hay chon mot dong trong bang ben trai.",
            AutoSize = true,
            Margin = new Padding(0, 12, 0, 0)
        };

        var wrapper = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            RowCount = 5,
            ColumnCount = 1,
            AutoSize = true
        };
        wrapper.Controls.Add(titleLabel, 0, 0);
        wrapper.Controls.Add(apiLabel, 0, 1);
        wrapper.Controls.Add(_lblEditorMode, 0, 2);
        wrapper.Controls.Add(_lblSelectedBook, 0, 3);
        wrapper.Controls.Add(formTable, 0, 4);
        wrapper.Controls.Add(noteLabel, 0, 5);

        container.Controls.Add(wrapper);
        return container;
    }

    private void ConfigureGrid()
    {
        _gridBooks.Dock = DockStyle.Fill;
        _gridBooks.BackgroundColor = Color.White;
        _gridBooks.BorderStyle = BorderStyle.None;
        _gridBooks.AllowUserToAddRows = false;
        _gridBooks.AllowUserToDeleteRows = false;
        _gridBooks.AllowUserToResizeRows = false;
        _gridBooks.MultiSelect = false;
        _gridBooks.ReadOnly = true;
        _gridBooks.RowHeadersVisible = false;
        _gridBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridBooks.AutoGenerateColumns = false;
        _gridBooks.DataSource = _bookBindingSource;

        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.Title),
            HeaderText = "Ten sach",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 180
        });
        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.Author),
            HeaderText = "Tac gia",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 120
        });
        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.CategoryName),
            HeaderText = "The loai",
            Width = 120
        });
        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.Price),
            HeaderText = "Gia",
            Width = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.PublishedYear),
            HeaderText = "Nam XB",
            Width = 80
        });
        _gridBooks.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BookItem.Quantity),
            HeaderText = "So luong",
            Width = 85
        });
    }

    private void WireEvents()
    {
        _btnSearch.Click += async (_, _) => await SearchBooksAsync();
        _btnRefresh.Click += async (_, _) => await InitializeAsync();
        _btnAdd.Click += async (_, _) => await AddBookAsync();
        _btnUpdate.Click += async (_, _) => await UpdateBookAsync();
        _btnDelete.Click += async (_, _) => await DeleteBookAsync();
        _btnClearForm.Click += (_, _) => ResetEditor();
        _btnBrowseImage.Click += (_, _) => BrowseImage();
        _txtImagePath.Click += (_, _) => BrowseImage();
        _txtImagePath.DoubleClick += (_, _) => BrowseImage();
        _txtKeyword.KeyDown += async (_, eventArgs) =>
        {
            if (eventArgs.KeyCode == Keys.Enter)
            {
                eventArgs.Handled = true;
                eventArgs.SuppressKeyPress = true;
                await SearchBooksAsync();
            }
        };
        _gridBooks.SelectionChanged += (_, _) => SyncEditorWithCurrentSelection();
        _gridBooks.CellClick += (_, _) => SyncEditorWithCurrentSelection();
    }

    private async Task InitializeAsync()
    {
        try
        {
            SetBusy(true, "Dang tai danh muc va du lieu sach...");
            var categories = await _apiClient.GetCategoriesAsync();
            BindCategories(categories);
            await SearchBooksAsync();
            ResetEditor(clearStatus: false);
            _lblStatus.Text = $"Da ket noi BookAPI thanh cong luc {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception exception)
        {
            _lblStatus.Text = "Khong ket noi duoc BookAPI.";
            MessageBox.Show(
                $"Khong ket noi duoc BookAPI tai http://localhost:9999.\r\n\r\nChi tiet: {exception.Message}",
                "Loi ket noi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void BindCategories(IReadOnlyCollection<CategoryItem> categories)
    {
        var searchCategories = new List<CategoryItem>
        {
            new() { Id = 0, Name = "Tat ca the loai" }
        };
        searchCategories.AddRange(categories.Select(category => new CategoryItem
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        }));

        var editorCategories = categories.Select(category => new CategoryItem
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        }).ToList();

        _cboSearchCategory.DataSource = searchCategories;
        _cboSearchCategory.DisplayMember = nameof(CategoryItem.Name);
        _cboSearchCategory.ValueMember = nameof(CategoryItem.Id);

        _cboAddCategory.DataSource = editorCategories;
        _cboAddCategory.DisplayMember = nameof(CategoryItem.Name);
        _cboAddCategory.ValueMember = nameof(CategoryItem.Id);
    }

    private async Task SearchBooksAsync()
    {
        try
        {
            SetBusy(true, "Dang tim kiem sach...");
            var selectedCategory = _cboSearchCategory.SelectedItem as CategoryItem;
            var books = await _apiClient.SearchBooksAsync(
                _txtKeyword.Text,
                selectedCategory is not null && selectedCategory.Id > 0 ? selectedCategory.Id : null);

            _bookBindingSource.DataSource = books;
            _lblStatus.Text = $"Tim thay {books.Count} sach.";
            ShowSelectedBookImage();
        }
        catch (Exception exception)
        {
            _lblStatus.Text = "Tim kiem that bai.";
            MessageBox.Show(
                $"Khong the lay du lieu sach.\r\n\r\nChi tiet: {exception.Message}",
                "Loi tim kiem",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task AddBookAsync()
    {
        if (!TryBuildEditorModel(out var model))
        {
            return;
        }

        try
        {
            SetBusy(true, "Dang them sach moi...");
            await _apiClient.AddBookAsync(model!);
            await SearchBooksAsync();
            ResetEditor(clearStatus: false);
            MessageBox.Show(
                "Them sach thanh cong.",
                "Thanh cong",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Khong the them sach.\r\n\r\nChi tiet: {exception.Message}",
                "Loi them sach",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task UpdateBookAsync()
    {
        if (_editingBook is null)
        {
            MessageBox.Show(
                "Hay chon mot sach trong bang ben trai truoc khi cap nhat.",
                "Chua chon sach",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!TryBuildEditorModel(out var model))
        {
            return;
        }

        try
        {
            SetBusy(true, "Dang cap nhat sach...");
            await _apiClient.UpdateBookAsync(_editingBook.Id, model!);
            await SearchBooksAsync();
            _lblStatus.Text = $"Da cap nhat sach ID = {_editingBook.Id}.";
            MessageBox.Show(
                "Cap nhat sach thanh cong.",
                "Thanh cong",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Khong the cap nhat sach.\r\n\r\nChi tiet: {exception.Message}",
                "Loi cap nhat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task DeleteBookAsync()
    {
        if (_editingBook is null)
        {
            MessageBox.Show(
                "Hay chon mot sach trong bang ben trai truoc khi xoa.",
                "Chua chon sach",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var confirmation = MessageBox.Show(
            $"Ban co chac muon xoa sach \"{_editingBook.Title}\" (ID = {_editingBook.Id}) khong?",
            "Xac nhan xoa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            SetBusy(true, "Dang xoa sach...");
            var deletedBookId = _editingBook.Id;
            await _apiClient.DeleteBookAsync(deletedBookId);
            await SearchBooksAsync();
            ResetEditor(clearStatus: false);
            _lblStatus.Text = $"Da xoa sach ID = {deletedBookId}.";
            MessageBox.Show(
                "Xoa sach thanh cong.",
                "Thanh cong",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Khong the xoa sach.\r\n\r\nChi tiet: {exception.Message}",
                "Loi xoa sach",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private bool TryBuildEditorModel(out BookCreateModel? model)
    {
        model = null;

        var selectedCategory = _cboAddCategory.SelectedItem as CategoryItem;
        if (string.IsNullOrWhiteSpace(_txtTitle.Text) || string.IsNullOrWhiteSpace(_txtAuthor.Text) || selectedCategory is null)
        {
            MessageBox.Show(
                "Vui long nhap day du Ten sach, Tac gia va The loai.",
                "Thieu du lieu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(_selectedUploadImagePath) && !File.Exists(_selectedUploadImagePath))
        {
            MessageBox.Show(
                "Duong dan anh bia moi khong ton tai.",
                "Sai du lieu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        model = new BookCreateModel
        {
            Title = _txtTitle.Text.Trim(),
            Author = _txtAuthor.Text.Trim(),
            Price = _numPrice.Value,
            PublishedYear = (int)_numYear.Value,
            Quantity = (int)_numQuantity.Value,
            Description = string.IsNullOrWhiteSpace(_txtDescription.Text) ? null : _txtDescription.Text.Trim(),
            CategoryId = selectedCategory.Id,
            ImageFilePath = _selectedUploadImagePath
        };

        return true;
    }

    private void BrowseImage()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.webp",
            Title = "Chon anh bia sach"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _selectedUploadImagePath = dialog.FileName;
        _txtImagePath.Text = dialog.FileName;
        ShowImage(dialog.FileName);
    }

    private void SyncEditorWithCurrentSelection()
    {
        ShowSelectedBookImage();

        if (_bookBindingSource.Current is not BookItem currentBook)
        {
            return;
        }

        LoadBookIntoEditor(currentBook);
    }

    private void ShowSelectedBookImage()
    {
        if (_bookBindingSource.Current is not BookItem currentBook)
        {
            ShowImage(null);
            return;
        }

        ShowImage(currentBook.ImageUrl);
    }

    private void LoadBookIntoEditor(BookItem book)
    {
        _editingBook = book;
        _selectedUploadImagePath = null;

        _txtTitle.Text = book.Title;
        _txtAuthor.Text = book.Author;
        _numPrice.Value = Math.Max(_numPrice.Minimum, Math.Min(_numPrice.Maximum, book.Price));
        _numYear.Value = Math.Max(_numYear.Minimum, Math.Min(_numYear.Maximum, book.PublishedYear));
        _numQuantity.Value = Math.Max(_numQuantity.Minimum, Math.Min(_numQuantity.Maximum, book.Quantity));
        _txtDescription.Text = book.Description ?? string.Empty;
        _cboAddCategory.SelectedValue = book.CategoryId;
        _txtImagePath.Text = string.IsNullOrWhiteSpace(book.ImagePath)
            ? "(Sach nay chua co anh bia)"
            : $"Anh hien tai: {book.ImagePath}";

        _lblEditorMode.Text = "Che do hien tai: Sua / Xoa";
        _lblSelectedBook.Text = $"Dang chon sach ID = {book.Id} - {book.Title}";
        _btnUpdate.Enabled = true;
        _btnDelete.Enabled = true;
    }

    private void ShowImage(string? imageLocation)
    {
        _picPreview.ImageLocation = null;
        _picPreview.Image = null;

        if (string.IsNullOrWhiteSpace(imageLocation))
        {
            return;
        }

        try
        {
            _picPreview.LoadAsync(imageLocation);
        }
        catch
        {
            _picPreview.ImageLocation = null;
            _picPreview.Image = null;
        }
    }

    private void ResetEditor(bool clearStatus = true)
    {
        _editingBook = null;
        _selectedUploadImagePath = null;

        _txtTitle.Clear();
        _txtAuthor.Clear();
        _txtDescription.Clear();
        _txtImagePath.Clear();
        _numPrice.Value = 0;
        _numYear.Value = Math.Max(_numYear.Minimum, Math.Min(_numYear.Maximum, DateTime.Now.Year));
        _numQuantity.Value = 1;

        if (_cboAddCategory.Items.Count > 0)
        {
            _cboAddCategory.SelectedIndex = 0;
        }

        _lblEditorMode.Text = "Che do hien tai: Them moi";
        _lblSelectedBook.Text = "Chon mot dong ben trai de sua hoac xoa.";
        _btnUpdate.Enabled = false;
        _btnDelete.Enabled = false;

        if (clearStatus)
        {
            _lblStatus.Text = "Da xoa noi dung form. Ban co the them sach moi.";
        }
    }

    private void SetBusy(bool isBusy, string? statusText = null)
    {
        UseWaitCursor = isBusy;
        _btnSearch.Enabled = !isBusy;
        _btnRefresh.Enabled = !isBusy;
        _btnAdd.Enabled = !isBusy;
        _btnUpdate.Enabled = !isBusy && _editingBook is not null;
        _btnDelete.Enabled = !isBusy && _editingBook is not null;
        _btnClearForm.Enabled = !isBusy;
        _btnBrowseImage.Enabled = !isBusy;

        if (!string.IsNullOrWhiteSpace(statusText))
        {
            _lblStatus.Text = statusText;
        }
    }

    private static void ConfigureInputControl(Control control)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 3, 0, 10);
    }

    private static void AddFormRow(TableLayoutPanel table, int rowIndex, string labelText, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(new Label
        {
            Text = labelText,
            AutoSize = true,
            Padding = new Padding(0, 8, 8, 0)
        }, 0, rowIndex);
        table.Controls.Add(control, 1, rowIndex);
    }
}
