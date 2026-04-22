using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Monster1
{
    public class Monster
    {

        public string Name { get; set; }
        public int Health { get; set; }
        public int AttackPower { get; set; }

        public Monster(string name, int health, int power)
        {
           Name = name;
            Health = health;
            AttackPower = power;

        }
    }
}
