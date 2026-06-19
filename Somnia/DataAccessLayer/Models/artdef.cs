using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi consolidati Articoli per magazzino
/// </summary>
[PrimaryKey("ad_codart", "ad_magaz", "ad_fase", "codditt")]
[Table("artdef")]
[Index("ad_magaz", "ad_codart", Name = "artdef_i247_99")]
public partial class artdef
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ad_codart { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short ad_magaz { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_esist { get; set; }

    /// <summary>
    /// Carichi da fornitori
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_carfor { get; set; }

    /// <summary>
    /// Carichi da produzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_carpro { get; set; }

    /// <summary>
    /// Carichi vari
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_carvar { get; set; }

    /// <summary>
    /// Resi da clienti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_rescli { get; set; }

    /// <summary>
    /// Scarichi a Clienti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_scacli { get; set; }

    /// <summary>
    /// Scarichi a produzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_scapro { get; set; }

    /// <summary>
    /// Scarichi vari
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_scavar { get; set; }

    /// <summary>
    /// Resi a fornitori
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_resfor { get; set; }

    /// <summary>
    /// Giacenza iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_giaini { get; set; }

    /// <summary>
    /// Valore Carichi fornitori
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vcarfor { get; set; }

    /// <summary>
    /// Valore Carichi da produzione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vcarpro { get; set; }

    /// <summary>
    /// Valore Carichi Vari
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vcarvar { get; set; }

    /// <summary>
    /// Valore resi da clienti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vrescli { get; set; }

    /// <summary>
    /// Valore Scarichi a clienti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vscacli { get; set; }

    /// <summary>
    /// Valore Scarichi a produzione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vscapro { get; set; }

    /// <summary>
    /// Valore Scarichi vari
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vscavar { get; set; }

    /// <summary>
    /// Valore Resi a fornitori
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vresfor { get; set; }

    /// <summary>
    /// Valore Giacenza iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_vgiaini { get; set; }

    /// <summary>
    /// Sommatoria per calcolo giacenza media
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ad_sommat { get; set; }

    /// <summary>
    /// Valore esistenza
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ad_valesi { get; set; }

    /// <summary>
    /// Tipo Valorizz. applicato
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ad_tipval { get; set; } = null!;

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short ad_fase { get; set; }

    [ForeignKey("ad_codart, codditt")]
    [InverseProperty("artdefs")]
    public virtual artico artico { get; set; } = null!;

    [ForeignKey("ad_magaz, codditt")]
    [InverseProperty("artdefs")]
    public virtual tabmaga tabmaga { get; set; } = null!;
}
