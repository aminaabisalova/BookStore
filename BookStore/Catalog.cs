using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore
{
    public class Catalog : IEnumerable<Product>, IComparable<Catalog>
    {
        private List<Product> products { get; set; }
        public int Count = 0;

        public Catalog(string filename)
        {
            products = new List<Product>();
            StreamReader reader = new StreamReader(filename);
            while (!reader.EndOfStream)
            {
                string s = reader.ReadLine();
                string[] ss = s.Split("|");
                Product p;
                switch (ss[0])
                {
                    case "e":
                        p = new ElectronicProduct(ss[1], ss[2], Convert.ToDecimal(ss[3]), ss[4], ss[5]);
                        break;
                    case "d":
                        p = new DiscountProduct(ss[1], ss[2], Convert.ToDecimal(ss[3]), ss[4], float.Parse(ss[5]));
                        break;
                    default:
                        p = new PhysicalProduct(ss[1], ss[2], Convert.ToDecimal(ss[3]), ss[4], Convert.ToDecimal(ss[5]));
                        break;
                }
                products.Add(p);
                Count++;
            }
            reader.Close();
        }

        public Product this[int index]
        {
            get { return products[index]; }

            set { products[index] = value; }
        }

        public Product? GetById(int id)
        {
            foreach (var item in products)
            {
                if (item.Id == id) return item;
            }
            return null;
        }

        public IEnumerator<Product> GetEnumerator()
        {
            return products.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return products.GetEnumerator();
        }

        public int CompareTo(Catalog other)
        {
            if (other == null) return 1;
            if (Count > other.Count) return 1;
            if (Count < other.Count) return -1;
            return 0;
        }

        public void SortByName(bool ascending)
        {
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    int res = string.Compare(products[j].Name, products[j + 1].Name);
                    bool change;
                    if (ascending)
                        change = res > 0;
                    else
                        change = res < 0;

                    if (change)
                    {
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
        }

        public void SortByPrice(bool ascending)
        {
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 0; j < products.Count - 1 - i; j++)
                {
                    decimal p1 = products[j].GetPrice();
                    decimal p2 = products[j + 1].GetPrice();
                    int res;
                    if (p1 > p2) res = 1;
                    else if (p1 < p2) res = -1;
                    else res = 0;

                    bool change;
                    if (ascending)
                        change = res > 0;
                    else
                        change = res < 0;

                    if (change)
                    {
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }

        }
    }
}
