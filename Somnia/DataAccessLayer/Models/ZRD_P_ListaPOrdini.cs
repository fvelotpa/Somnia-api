using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("numord", "anno", "serie", "tipork", "riga", "codditt")]
[Table("ZRD_P_ListaPOrdini")]
public partial class ZRD_P_ListaPOrdini
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    [Key]
    public short anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string serie { get; set; } = null!;

    [Key]
    public int numord { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Fl_Prelevato { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataElab { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Utente { get; set; }
}
