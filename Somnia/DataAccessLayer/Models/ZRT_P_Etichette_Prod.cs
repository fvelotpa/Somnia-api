using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID", "CodArt")]
[Table("ZRT_P_Etichette_Prod")]
public partial class ZRT_P_Etichette_Prod
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string CodArt { get; set; } = null!;

    public int? conto { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? NomeEtichetta { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? DescEti { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NomeF { get; set; }

    public DateOnly? DataAgg { get; set; }

    public DateOnly? DataScad { get; set; }

    public DateOnly? DtUltAgg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Operatore { get; set; }

    public int? Numeratore { get; set; }
}
