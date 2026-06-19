using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID", "Data", "Codice", "Fornitore")]
[Table("ZRD_P_FabSoll")]
public partial class ZRD_P_FabSoll
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Titolo { get; set; }

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime Data { get; set; }

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string Codice { get; set; } = null!;

    [StringLength(120)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? UM { get; set; }

    public int? CodFor { get; set; }

    [Key]
    [StringLength(120)]
    [Unicode(false)]
    public string Fornitore { get; set; } = null!;

    public double? Esistenza_TPA { get; set; }

    public double? Esistenza_Maga { get; set; }

    public double? FabData { get; set; }

    public double? ImpProdData { get; set; }

    public double? ImpCliData { get; set; }

    public double? Mancanti { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data_Prec { get; set; }

    public double? Mancanti_Prec { get; set; }

    public double? ImpTrasfData { get; set; }

    public double? OrdProdData { get; set; }

    public double? OrdForData { get; set; }

    public double? DisponData { get; set; }

    public double? impProd { get; set; }

    public double? ImpCli { get; set; }

    public double? ImpTrasf { get; set; }

    public double? OrdProd { get; set; }

    public double? OrdFor { get; set; }

    public double? PropMRP { get; set; }

    public double? Dispon { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSoll { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TipoSol { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FL_Invio { get; set; }

    public int? Colore { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataSollPrec { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? NotePrec { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Visibile { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string FlModFor { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? CodArtFor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DesNoteFOr { get; set; }
}
