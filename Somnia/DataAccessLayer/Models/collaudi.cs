using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collaudi (controlli effettuati)
/// </summary>
[PrimaryKey("ce_annocoll", "ce_progrcoll", "codditt")]
[Table("collaudi")]
public partial class collaudi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno collaudo
    /// </summary>
    [Key]
    public short ce_annocoll { get; set; }

    /// <summary>
    /// N. id. collaudo
    /// </summary>
    [Key]
    public int ce_progrcoll { get; set; }

    /// <summary>
    /// Tipo controllo effettuato
    /// </summary>
    public short ce_codtcon { get; set; }

    /// <summary>
    /// cod. piano di camp.
    /// </summary>
    public short ce_codpcam { get; set; }

    /// <summary>
    /// cod. classe qualità
    /// </summary>
    public short ce_codclaq { get; set; }

    /// <summary>
    /// cod. livello
    /// </summary>
    public short ce_codlivq { get; set; }

    /// <summary>
    /// data controllo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ce_dtcontr { get; set; }

    /// <summary>
    /// qta da controllare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ce_qtadacon { get; set; }

    /// <summary>
    /// qta controllata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ce_qtacontr { get; set; }

    /// <summary>
    /// Risultato (conforme , non conf. con riserva)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ce_result { get; set; } = null!;

    /// <summary>
    /// qta non conforme
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ce_qtanconf { get; set; }

    /// <summary>
    /// inseriti dati qualità (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ce_insdati { get; set; } = null!;

    /// <summary>
    /// trattala la non conformità (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ce_trattato { get; set; } = null!;

    /// <summary>
    /// Nome rilevatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ce_rilev { get; set; }

    /// <summary>
    /// cod. tipo difetto principale rilevato
    /// </summary>
    public short ce_codtdif { get; set; }

    /// <summary>
    /// Numero dei dieftti riscontrati
    /// </summary>
    public short ce_numdif { get; set; }

    [InverseProperty("collaudi")]
    public virtual ICollection<collsotl> collsotls { get; set; } = new List<collsotl>();
}
