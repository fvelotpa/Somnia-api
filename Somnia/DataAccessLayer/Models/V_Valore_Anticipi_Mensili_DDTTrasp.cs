using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Valore_Anticipi_Mensili_DDTTrasp
{
    [Column("Row#")]
    public long? Row_ { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int? Anno { get; set; }

    public int? Mese { get; set; }

    [Column(TypeName = "money")]
    public decimal? Importo { get; set; }

    [Column(TypeName = "money")]
    public decimal? Prog { get; set; }
}
