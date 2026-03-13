using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLib.model
{
    public class PizzaMenu
    {
        // aggregering - instans felt
        private List<Pizza> _pizzas;

        // konstruktør
        public PizzaMenu()
        {
            _pizzas = new List<Pizza>();
        }
        public PizzaMenu(List<Pizza> pizzas)
        {
            _pizzas = pizzas;
        }

        // properties
        public List<Pizza> Pizzas
        {
            get { return _pizzas; }
            set { _pizzas = value; }
        }


        // metoder
        public void Add(Pizza pizza)
        {
            _pizzas.Add(pizza);
        }

        // flere metoder



        public override string ToString()
        {
            string resultat = "[";

            foreach (Pizza pizza in _pizzas)
            {
                resultat = resultat + pizza + ", ";
            }
            resultat = resultat + "]";


            return resultat;
        }
    }
}
