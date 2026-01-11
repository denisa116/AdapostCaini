using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapostCaini.Maui.Models;

public class Cage
{
    public int ID { get; set; }
    public string Code { get; set; } = "";  // ex: C-01
    public int Capacity { get; set; }
}
