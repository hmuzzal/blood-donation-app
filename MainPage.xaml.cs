using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BloodDonationApp;

public partial class MainPage : ContentPage
{
    private readonly Dictionary<string, Dictionary<string, List<string>>> _addressBook = new()
    {
        ["Dhaka"] = new()
        {
            ["Dhaka"] = ["Dhanmondi", "Mirpur", "Uttara", "Mohammadpur"],
            ["Gazipur"] = ["Tongi", "Sreepur", "Kaliakair"],
            ["Narayanganj"] = ["Fatullah", "Rupganj", "Sonargaon"],
        },
        ["Chattogram"] = new()
        {
            ["Chattogram"] = ["Pahartali", "Panchlaish", "Kotwali"],
            ["Cox's Bazar"] = ["Teknaf", "Ukhiya", "Ramu"],
            ["Cumilla"] = ["Daudkandi", "Burichong", "Laksam"],
        },
        ["Rajshahi"] = new()
        {
            ["Rajshahi"] = ["Boalia", "Motihar", "Paba"],
            ["Bogura"] = ["Shibganj", "Kahaloo", "Dupchanchia"],
            ["Pabna"] = ["Ishwardi", "Bera", "Atgharia"],
        },
        ["Khulna"] = new()
        {
            ["Khulna"] = ["Sonadanga", "Khalishpur", "Dumuria"],
            ["Jessore"] = ["Sadar", "Bagherpara", "Jhikargacha"],
            ["Satkhira"] = ["Shyamnagar", "Kaliganj", "Tala"],
        },
        ["Sylhet"] = new()
        {
            ["Sylhet"] = ["Beanibazar", "Golapganj", "Zakiganj"],
            ["Moulvibazar"] = ["Kulaura", "Sreemangal", "Rajnagar"],
            ["Habiganj"] = ["Madhabpur", "Chunarughat", "Nabiganj"],
        },
        ["Barishal"] = new()
        {
            ["Barishal"] = ["Babuganj", "Bakerganj", "Banaripara"],
            ["Bhola"] = ["Char Fasson", "Lalmohan", "Borhanuddin"],
            ["Patuakhali"] = ["Bauphal", "Galachipa", "Kalapara"],
        },
        ["Rangpur"] = new()
        {
            ["Rangpur"] = ["Badarganj", "Gangachara", "Pirgachha"],
            ["Dinajpur"] = ["Birampur", "Fulbari", "Parbatipur"],
            ["Kurigram"] = ["Nageshwari", "Rajarhat", "Ulipur"],
        },
        ["Mymensingh"] = new()
        {
            ["Mymensingh"] = ["Trishal", "Muktagacha", "Bhaluka"],
            ["Jamalpur"] = ["Melandaha", "Sarishabari", "Islampur"],
            ["Netrokona"] = ["Atpara", "Barhatta", "Durgapur"],
        },
    };

    private readonly List<string> _villageOptions = ["Village Center", "North Para", "South Para", "West Para"];
    private readonly List<string> _bloodGroups = ["A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];
    private readonly List<string> _roles = ["Donor", "Admin"];
    private readonly ObservableCollection<DonorProfile> _donors = [];

    private DonorProfile? _currentUser;
    private bool _isUpdatingUi;

    public MainPage()
    {
        InitializeComponent();
        SeedDonors();
        ConfigurePickers();
        DonorCollectionView.ItemsSource = _donors;
        ShowLogin();
    }

    private void SeedDonors()
    {
        _donors.Add(new DonorProfile
        {
            FirstName = "Rahim",
            LastName = "Uddin",
            Phone = "01711001122",
            Password = "123456",
            Email = "rahim@example.com",
            Role = "Donor",
            BloodGroup = "A+",
            FullAddress = "House 12, Road 7, Dhanmondi, Dhaka",
            Division = "Dhaka",
            District = "Dhaka",
            City = "Dhanmondi",
            Village = "Village Center",
            Occupation = "Teacher",
            Weight = "68 kg",
            LastDonation = "12 Jan 2026",
            Availability = "Available now",
            Notes = "Can donate in emergency cases.",
            PhotoUrl = "",
        });

        _donors.Add(new DonorProfile
        {
            FirstName = "Nusrat",
            LastName = "Jahan",
            Phone = "01822003344",
            Password = "123456",
            Email = "nusrat@example.com",
            Role = "Admin",
            BloodGroup = "O+",
            FullAddress = "Panchlaish residential area, Chattogram",
            Division = "Chattogram",
            District = "Chattogram",
            City = "Panchlaish",
            Village = "North Para",
            Occupation = "Coordinator",
            Weight = "59 kg",
            LastDonation = "02 Feb 2026",
            Availability = "On request",
            Notes = "Manages local donor network.",
            PhotoUrl = "",
        });

        _donors.Add(new DonorProfile
        {
            FirstName = "Sabbir",
            LastName = "Hasan",
            Phone = "01933004455",
            Password = "123456",
            Email = "sabbir@example.com",
            Role = "Donor",
            BloodGroup = "B-",
            FullAddress = "Zakiganj Bazar Road, Sylhet",
            Division = "Sylhet",
            District = "Sylhet",
            City = "Zakiganj",
            Village = "South Para",
            Occupation = "Student",
            Weight = "62 kg",
            LastDonation = "20 Dec 2025",
            Availability = "Available weekends",
            Notes = "Prefers advance notice.",
            PhotoUrl = "",
        });
    }

    private void ConfigurePickers()
    {
        RegisterRolePicker.ItemsSource = _roles;
        RegisterRolePicker.SelectedIndex = 0;

        BloodGroupPicker.ItemsSource = _bloodGroups;
        VillagePicker.ItemsSource = _villageOptions;
        DivisionPicker.ItemsSource = _addressBook.Keys.ToList();
    }

    private void ShowLogin()
    {
        LoginView.IsVisible = true;
        RegisterView.IsVisible = false;
        DashboardView.IsVisible = false;
        LoginErrorLabel.IsVisible = false;
        RegisterErrorLabel.IsVisible = false;
    }

    private void ShowRegister()
    {
        LoginView.IsVisible = false;
        RegisterView.IsVisible = true;
        DashboardView.IsVisible = false;
        LoginErrorLabel.IsVisible = false;
        RegisterErrorLabel.IsVisible = false;
    }

    private void ShowDashboard(DonorProfile user)
    {
        _currentUser = user;
        LoginView.IsVisible = false;
        RegisterView.IsVisible = false;
        DashboardView.IsVisible = true;
        LoginErrorLabel.IsVisible = false;
        RegisterErrorLabel.IsVisible = false;

        WelcomeLabel.Text = $"Welcome, {user.FirstName}";
        LoadProfileIntoForm(user);
        RefreshCurrentUserSummary();
    }

    private void LoadProfileIntoForm(DonorProfile user)
    {
        _isUpdatingUi = true;

        PhotoUrlEntry.Text = user.PhotoUrl;
        BloodGroupPicker.SelectedItem = user.BloodGroup;
        FullAddressEditor.Text = user.FullAddress;
        OccupationEntry.Text = user.Occupation;
        WeightEntry.Text = user.Weight;
        LastDonationEntry.Text = user.LastDonation;
        AvailabilityEntry.Text = user.Availability;
        NotesEditor.Text = user.Notes;

        DivisionPicker.SelectedItem = user.Division;
        SetDistrictOptions(user.Division, user.District);
        SetCityOptions(user.Division, user.District, user.City);
        VillagePicker.SelectedItem = user.Village;

        _isUpdatingUi = false;
    }

    private void SetDistrictOptions(string division, string? selectedDistrict = null)
    {
        var districts = _addressBook[division].Keys.ToList();
        DistrictPicker.ItemsSource = districts;
        DistrictPicker.SelectedItem = districts.Contains(selectedDistrict) ? selectedDistrict : districts.FirstOrDefault();
    }

    private void SetCityOptions(string division, string district, string? selectedCity = null)
    {
        var cities = _addressBook[division][district];
        CityPicker.ItemsSource = cities;
        CityPicker.SelectedItem = cities.Contains(selectedCity) ? selectedCity : cities.FirstOrDefault();
    }

    private void RefreshCurrentUserSummary()
    {
        if (_currentUser is null)
        {
            return;
        }

        ProfileInitialsLabel.Text = _currentUser.Initials;
        ProfileNameLabel.Text = _currentUser.FullName;
        ProfileRoleBloodLabel.Text = $"{_currentUser.Role} • {_currentUser.BloodGroup} • {_currentUser.Availability}";
        ProfileAddressLabel.Text = _currentUser.ShortAddress;
        DonorCollectionView.ItemsSource = null;
        DonorCollectionView.ItemsSource = _donors;
    }

    private void OnLoginClicked(object? sender, EventArgs e)
    {
        var phone = LoginPhoneEntry.Text?.Trim() ?? string.Empty;
        var password = LoginPasswordEntry.Text ?? string.Empty;

        var user = _donors.FirstOrDefault(x => x.Phone == phone && x.Password == password);
        if (user is null)
        {
            LoginErrorLabel.Text = "Phone number or password did not match.";
            LoginErrorLabel.IsVisible = true;
            return;
        }

        LoginPhoneEntry.Text = string.Empty;
        LoginPasswordEntry.Text = string.Empty;
        ShowDashboard(user);
    }

    private void OnRegisterClicked(object? sender, EventArgs e)
    {
        var firstName = RegisterFirstNameEntry.Text?.Trim() ?? string.Empty;
        var lastName = RegisterLastNameEntry.Text?.Trim() ?? string.Empty;
        var phone = RegisterPhoneEntry.Text?.Trim() ?? string.Empty;
        var password = RegisterPasswordEntry.Text ?? string.Empty;
        var email = RegisterEmailEntry.Text?.Trim() ?? string.Empty;
        var role = RegisterRolePicker.SelectedItem?.ToString() ?? "Donor";

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
        {
            RegisterErrorLabel.Text = "First name, phone number, and password are required.";
            RegisterErrorLabel.IsVisible = true;
            return;
        }

        if (_donors.Any(x => x.Phone == phone))
        {
            RegisterErrorLabel.Text = "This phone number is already registered.";
            RegisterErrorLabel.IsVisible = true;
            return;
        }

        var division = _addressBook.Keys.First();
        var district = _addressBook[division].Keys.First();
        var city = _addressBook[division][district].First();

        var newUser = new DonorProfile
        {
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            Password = password,
            Email = email,
            Role = role,
            BloodGroup = "A+",
            FullAddress = string.Empty,
            Division = division,
            District = district,
            City = city,
            Village = _villageOptions.First(),
            Occupation = string.Empty,
            Weight = string.Empty,
            LastDonation = string.Empty,
            Availability = "Available now",
            Notes = string.Empty,
            PhotoUrl = string.Empty,
        };

        _donors.Insert(0, newUser);
        RegisterFirstNameEntry.Text = string.Empty;
        RegisterLastNameEntry.Text = string.Empty;
        RegisterPhoneEntry.Text = string.Empty;
        RegisterPasswordEntry.Text = string.Empty;
        RegisterEmailEntry.Text = string.Empty;
        RegisterRolePicker.SelectedIndex = 0;

        ShowDashboard(newUser);
    }

    private void OnGoToRegisterClicked(object? sender, EventArgs e) => ShowRegister();

    private void OnGoToLoginClicked(object? sender, EventArgs e) => ShowLogin();

    private void OnLogoutClicked(object? sender, EventArgs e)
    {
        _currentUser = null;
        ShowLogin();
    }

    private void OnDivisionChanged(object? sender, EventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi || DivisionPicker.SelectedItem is not string division)
        {
            return;
        }

        _currentUser.Division = division;
        _currentUser.District = _addressBook[division].Keys.First();
        _currentUser.City = _addressBook[division][_currentUser.District].First();

        _isUpdatingUi = true;
        SetDistrictOptions(division, _currentUser.District);
        SetCityOptions(division, _currentUser.District, _currentUser.City);
        _isUpdatingUi = false;
        RefreshCurrentUserSummary();
    }

    private void OnDistrictChanged(object? sender, EventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi || DivisionPicker.SelectedItem is not string division || DistrictPicker.SelectedItem is not string district)
        {
            return;
        }

        _currentUser.District = district;
        _currentUser.City = _addressBook[division][district].First();

        _isUpdatingUi = true;
        SetCityOptions(division, district, _currentUser.City);
        _isUpdatingUi = false;
        RefreshCurrentUserSummary();
    }

    private void OnCityChanged(object? sender, EventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi || CityPicker.SelectedItem is not string city)
        {
            return;
        }

        _currentUser.City = city;
        RefreshCurrentUserSummary();
    }

    private void OnVillageChanged(object? sender, EventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi || VillagePicker.SelectedItem is not string village)
        {
            return;
        }

        _currentUser.Village = village;
        RefreshCurrentUserSummary();
    }

    private void OnBloodGroupChanged(object? sender, EventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi || BloodGroupPicker.SelectedItem is not string bloodGroup)
        {
            return;
        }

        _currentUser.BloodGroup = bloodGroup;
        RefreshCurrentUserSummary();
    }

    private void OnProfileTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_currentUser is null || _isUpdatingUi)
        {
            return;
        }

        _currentUser.PhotoUrl = PhotoUrlEntry.Text ?? string.Empty;
        _currentUser.FullAddress = FullAddressEditor.Text ?? string.Empty;
        _currentUser.Occupation = OccupationEntry.Text ?? string.Empty;
        _currentUser.Weight = WeightEntry.Text ?? string.Empty;
        _currentUser.LastDonation = LastDonationEntry.Text ?? string.Empty;
        _currentUser.Availability = AvailabilityEntry.Text ?? string.Empty;
        _currentUser.Notes = NotesEditor.Text ?? string.Empty;
        RefreshCurrentUserSummary();
    }
}

public class DonorProfile : INotifyPropertyChanged
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _phone = string.Empty;
    private string _password = string.Empty;
    private string _email = string.Empty;
    private string _role = "Donor";
    private string _photoUrl = string.Empty;
    private string _bloodGroup = "A+";
    private string _fullAddress = string.Empty;
    private string _division = "Dhaka";
    private string _district = "Dhaka";
    private string _city = "Dhanmondi";
    private string _village = "Village Center";
    private string _occupation = string.Empty;
    private string _weight = string.Empty;
    private string _lastDonation = string.Empty;
    private string _availability = "Available now";
    private string _notes = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string FirstName
    {
        get => _firstName;
        set => SetProperty(ref _firstName, value, true);
    }

    public string LastName
    {
        get => _lastName;
        set => SetProperty(ref _lastName, value, true);
    }

    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Role
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    public string PhotoUrl
    {
        get => _photoUrl;
        set => SetProperty(ref _photoUrl, value);
    }

    public string BloodGroup
    {
        get => _bloodGroup;
        set => SetProperty(ref _bloodGroup, value);
    }

    public string FullAddress
    {
        get => _fullAddress;
        set => SetProperty(ref _fullAddress, value);
    }

    public string Division
    {
        get => _division;
        set => SetProperty(ref _division, value, true);
    }

    public string District
    {
        get => _district;
        set => SetProperty(ref _district, value, true);
    }

    public string City
    {
        get => _city;
        set => SetProperty(ref _city, value, true);
    }

    public string Village
    {
        get => _village;
        set => SetProperty(ref _village, value, true);
    }

    public string Occupation
    {
        get => _occupation;
        set => SetProperty(ref _occupation, value);
    }

    public string Weight
    {
        get => _weight;
        set => SetProperty(ref _weight, value);
    }

    public string LastDonation
    {
        get => _lastDonation;
        set => SetProperty(ref _lastDonation, value);
    }

    public string Availability
    {
        get => _availability;
        set => SetProperty(ref _availability, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public string FullName => string.Join(" ", new[] { FirstName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));

    public string Initials
    {
        get
        {
            var first = string.IsNullOrWhiteSpace(FirstName) ? "?" : FirstName[..1].ToUpperInvariant();
            var last = string.IsNullOrWhiteSpace(LastName) ? string.Empty : LastName[..1].ToUpperInvariant();
            return $"{first}{last}";
        }
    }

    public string ShortAddress => $"{City}, {District}, {Division}";

    private void SetProperty(ref string field, string value, bool notifyDerived = false, [CallerMemberName] string propertyName = "")
    {
        if (field == value)
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        if (notifyDerived)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FullName)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Initials)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShortAddress)));
        }
    }
}
