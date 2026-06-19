using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ce_annocoll", "ce_progrcoll", "codditt")]
[Table("TTCOLLAUDI")]
[Index("ce_mmcodart", Name = "TTCOLLAUDI_nc_mmcodart")]
public partial class TTCOLLAUDI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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

    /// <summary>
    /// tipo rk (da qui campi aggiunti da altre tabelle)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ce_mmtipork { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    public short ce_mmanno { get; set; }

    /// <summary>
    /// serie docum.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ce_mmserie { get; set; } = null!;

    /// <summary>
    /// n. doc. di lav.
    /// </summary>
    public int ce_mmnumdoc { get; set; }

    /// <summary>
    /// riga movmag (o zero se agg. solo a testmag)
    /// </summary>
    public int ce_mmiga { get; set; }

    /// <summary>
    /// riga progressivo
    /// </summary>
    public int ce_mmrigaa { get; set; }

    /// <summary>
    /// Fase (per tipi H)
    /// </summary>
    public short ce_mmfase { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ce_mmcodart { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ce_mmdescr { get; set; }

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ce_mmdesint { get; set; }

    /// <summary>
    /// note riga doc
    /// </summary>
    [Unicode(false)]
    public string? ce_mmnote { get; set; }

    /// <summary>
    /// Unita&apos; di misura prin
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ce_mmump { get; set; } = null!;

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ce_mmquant { get; set; }

    /// <summary>
    /// Tipo Documento ordine impegno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ce_mmortipo { get; set; }

    /// <summary>
    /// Anno Ordine/impegno
    /// </summary>
    public short ce_mmoranno { get; set; }

    /// <summary>
    /// Serie Ordine/impegno
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ce_mmorserie { get; set; }

    /// <summary>
    /// Numero Ordine/Impegno
    /// </summary>
    public int ce_mmornum { get; set; }

    /// <summary>
    /// Riga Ordine/impegno
    /// </summary>
    public int ce_mmorriga { get; set; }

    /// <summary>
    /// Saldo/In Conto (S/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ce_mmsalcon { get; set; }

    /// <summary>
    /// commessa da movmag
    /// </summary>
    public int ce_mmcommeca { get; set; }

    /// <summary>
    /// lotto da movmag
    /// </summary>
    public int ce_mmlotto { get; set; }

    /// <summary>
    /// cod. cli/forn da testmag
    /// </summary>
    public int ce_mmconto { get; set; }

    /// <summary>
    /// data doc da testmag
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ce_mmdatdoc { get; set; }

    /// <summary>
    /// fase rif. ordine di lav. (attivit) da lavcent
    /// </summary>
    public short ce_mmorfase { get; set; }

    /// <summary>
    /// cod. tipo lavorazione da lavcent
    /// </summary>
    public short ce_mmcodlavo { get; set; }

    /// <summary>
    /// cod. centro da lavcent
    /// </summary>
    public short ce_mmcodcent { get; set; }

    /// <summary>
    /// cod. operio da lavcent
    /// </summary>
    public short ce_mmcodcope { get; set; }

    /// <summary>
    /// Quantità scartata da lavcent
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ce_mmqtascart { get; set; }

    /// <summary>
    /// Cod. Causale Magaz. da movmag
    /// </summary>
    public short ce_mmcausale { get; set; }
}
