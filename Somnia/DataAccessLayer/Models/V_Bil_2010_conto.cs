using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Bil_2010_conto
{
    public int? CLASSE { get; set; }

    public int? MASTRO { get; set; }

    public int pn_conto { get; set; }

    [Column(TypeName = "money")]
    public decimal? IMPORTO { get; set; }

    [Column(TypeName = "money")]
    public decimal? DARE { get; set; }

    [Column(TypeName = "money")]
    public decimal? AVERE { get; set; }
}
