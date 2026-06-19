using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class v_Bil_2010_mastro
{
    public int? CLASSE { get; set; }

    public int? MASTRO { get; set; }

    [Column(TypeName = "money")]
    public decimal? importo { get; set; }

    [Column(TypeName = "money")]
    public decimal? dare { get; set; }

    [Column(TypeName = "money")]
    public decimal? avere { get; set; }
}
