using Domins;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Domins;

public partial class TbShipingPackging : BaseTable
{


    public string? ShipingPackgingAname { get; set; }

    public string? ShipingPackgingEname { get; set; }




    public virtual ICollection<TbShipment> TbShippments { get; set; } = new List<TbShipment>();
}
