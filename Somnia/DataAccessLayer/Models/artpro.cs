using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi Correnti articoli per magazzino
/// </summary>
[PrimaryKey("ap_codart", "ap_magaz", "ap_fase", "codditt")]
[Table("artpro")]
[Index("ap_magaz", "ap_codart", Name = "artpro_i245_98")]
public partial class artpro
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ap_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino
    /// </summary>
    [Key]
    public short ap_magaz { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_esist { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_prenot { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_ordin { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_impeg { get; set; }

    /// <summary>
    /// Carichi Fornitore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_carfor { get; set; }

    /// <summary>
    /// Carichi da produzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_carpro { get; set; }

    /// <summary>
    /// Carichi Vari
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_carvar { get; set; }

    /// <summary>
    /// Resi da clienti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_rescli { get; set; }

    /// <summary>
    /// Scarichi Clienti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_scacli { get; set; }

    /// <summary>
    /// Scarichi a produzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_scapro { get; set; }

    /// <summary>
    /// Scarichi Vari
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_scavar { get; set; }

    /// <summary>
    /// Resi a fornitori
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_resfor { get; set; }

    /// <summary>
    /// Giacenza Iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_giaini { get; set; }

    /// <summary>
    /// Valore Prenotato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vprenot { get; set; }

    /// <summary>
    /// Valore Ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vordin { get; set; }

    /// <summary>
    /// Valore Impegnato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vimpeg { get; set; }

    /// <summary>
    /// Valore Carichi Fornitore
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vcarfor { get; set; }

    /// <summary>
    /// Valore Carichi da produz.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vcarpro { get; set; }

    /// <summary>
    /// Valore Carichi vari
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vcarvar { get; set; }

    /// <summary>
    /// Valore resi da clienti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vrescli { get; set; }

    /// <summary>
    /// Valore Scarichi Clienti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vscacli { get; set; }

    /// <summary>
    /// Valore Scarichi a produzione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vscapro { get; set; }

    /// <summary>
    /// Valore Scarichi vari
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vscavar { get; set; }

    /// <summary>
    /// Valore resi a fornitori
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vresfor { get; set; }

    /// <summary>
    /// Valore Giacenza iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ap_vgiaini { get; set; }

    /// <summary>
    /// Sommatoria per calcolo giacenza media
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_sommat { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_daordi { get; set; }

    [Column(TypeName = "money")]
    public decimal ap_vdaordi { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short ap_fase { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ap_ultagg { get; set; }

    [ForeignKey("ap_codart, codditt")]
    [InverseProperty("artpros")]
    public virtual artico artico { get; set; } = null!;

    [ForeignKey("ap_magaz, codditt")]
    [InverseProperty("artpros")]
    public virtual tabmaga tabmaga { get; set; } = null!;
}
