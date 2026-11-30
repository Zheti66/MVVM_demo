using _5var.Models;

namespace _5var.ViewModels
{
    public class TipViewModel : ViewModelBase
    {
        private readonly TipCalculator _calc = new();

        private string _billText = "1500";
        public string BillText
        {
            get => _billText;
            set { if (SetProperty(ref _billText, value)) Recalculate(); }
        }

        private string _tipText = "10";
        public string TipText
        {
            get => _tipText;
            set { if (SetProperty(ref _tipText, value)) Recalculate(); }
        }

        private string _peopleText = "2";
        public string PeopleText
        {
            get => _peopleText;
            set { if (SetProperty(ref _peopleText, value)) Recalculate(); }
        }

        private string _errorText = "";
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private string _tipAmountText = "";
        public string TipAmountText
        {
            get => _tipAmountText;
            private set => SetProperty(ref _tipAmountText, value);
        }

        private string _perPersonText = "";
        public string PerPersonText
        {
            get => _perPersonText;
            private set => SetProperty(ref _perPersonText, value);
        }

        private void Recalculate()
        {
            var error = _calc.Validate(BillText, TipText, PeopleText);
            if (error != null)
            {
                ErrorText = error;
                return;
            }
            ErrorText = "";
            var b = decimal.Parse(BillText);
            var t = decimal.Parse(TipText);
            var p = int.Parse(PeopleText);
            TipAmountText = $"Чаевые: {_calc.CalculateTip(b, t):N2}";
            PerPersonText = $"С каждого: {_calc.CalculatePerPerson(b, t, p):N2}";
        }
    }
}