using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumGenerator_MVVM.Model
{
    public class RandomNumModel
    {
        private Random _rand;

        public int num { get; private set; }

        public event EventHandler NumberGenerated;

        public RandomNumModel() 
        {
            _rand = new Random();
            NumberGenerated.Invoke(this, new EventArgs());
        }

        public void GenerateNumber()
        {
            num = _rand.Next(1,100);
        }
    }
}
