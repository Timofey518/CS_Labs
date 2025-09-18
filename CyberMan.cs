using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSport
{
    class CyberMan
    {
        public string nickname;
        public string team;
        public int maps;
        public int firePower;
        public double kd;
        public int earning;

        public CyberMan(string nickname_, string team_, int maps_, int firePower_, double kd_, int earning_)
        {
            this.nickname = nickname_;
            this.team = team_;
            this.maps = maps_;
            this.firePower = firePower_;
            this.kd = kd_;
            this.earning = earning_;
        }

        public override string ToString()
        {
            return $"Nick: {nickname}. Team: {team}. Maps: {maps}. FirePower: {firePower}. KD: {kd}. Earning: {earning}.";
        }
    }
}
