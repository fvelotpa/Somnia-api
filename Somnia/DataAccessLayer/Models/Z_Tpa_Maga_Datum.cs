using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("Utente", "Codditt", "Maga", "Codart")]
public partial class Z_Tpa_Maga_Datum
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string Utente { get; set; } = null!;

    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string Codditt { get; set; } = null!;

    [Key]
    public int Maga { get; set; }

    [Key]
    [StringLength(25)]
    public string Codart { get; set; } = null!;

    [StringLength(60)]
    [Unicode(false)]
    public string? DescArt { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? UM { get; set; }

    public double? Qta { get; set; }

    [StringLength(10)]
    public string? Data { get; set; }

    public double? Costo { get; set; }

    public int? nlistino { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? codfam { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? desfam { get; set; }

    public double? valore { get; set; }

    public int? cldec { get; set; }

    public double? v_cldec { get; set; }

    [StringLength(60)]
    public string? DescFor { get; set; }

    public int? ContoF { get; set; }
}
