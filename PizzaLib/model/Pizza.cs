using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLib.model
{
    public class Pizza
    {
        // instans felter
        private int _no;
        private string _name;
        private double _price;

        // konstruktør
        public Pizza()
        {
            _no = 0;
            _name = "";
            _price = 0;
        }
        public Pizza(int no, string name, double price)
        {
            _no = no;
            _name = name;
            _price = price;
        }

        // properties
        public int No
        {
            get { return _no; }
            set { _no = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public override string ToString()
        {
            return "No= " + No + ", Name= " + Name + ", Price= " + Price;
        }


    }
}
