using CommunityToolkit.Mvvm.Input;
using RandomNumGenerator_MVVM.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumGenerator_MVVM.ViewModel
{
    public class RandomNumViewModel : ViewModelBase
    {
        private RandomNumModel _model;

        public int Number { get { return _model.num; } private set; }

        public RelayCommand GenerateCommand { get; private set; }

        public RandomNumViewModel(RandomNumModel model) 
        {
            _model = model;
            _model.NumberGenerated += _randomNumberModel_numbergenerated;
            GenerateCommand = new RelayCommand(_model.GenerateNumber);

        }

        private void _randomNumberModel_numbergenerated(object s, EventArgs e)
        {
            OnPropertyChanged(nameof(Number));
        }
    }
}
