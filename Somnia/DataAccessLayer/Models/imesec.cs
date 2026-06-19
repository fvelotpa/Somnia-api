using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ies_anno", "ies_serie", "ies_idproj", "ies_vers", "ies_ivmid", "ies_progr")]
[Table("imesec")]
[Index("ies_idcanno", "ies_idcserie", "ies_idcidproj", "ies_idcvers", "ies_idcivmid", "ies_idcprogr", Name = "imesec_key2")]
[Index("ies_mmtipork", "ies_mmanno", "ies_mmserie", "ies_mmnumdoc", "ies_mmriga", Name = "imesec_key3")]
[Index("ies_accodattc", Name = "imesec_key4")]
[Index("codditt", "ies_anno", "ies_serie", "ies_idproj", "ies_vers", "ies_terzi", Name = "imesec_key5")]
public partial class imesec
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ies_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ies_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int ies_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int ies_vers { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    [Key]
    public int ies_ivmid { get; set; }

    /// <summary>
    /// ID progressivo univoco per ditta
    /// </summary>
    [Key]
    public int ies_progr { get; set; }

    /// <summary>
    /// Indica se è un servizio in conto terzi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ies_terzi { get; set; } = null!;

    /// <summary>
    /// Anno riga distribuzione costi
    /// </summary>
    public short? ies_idcanno { get; set; }

    /// <summary>
    /// Serie riga distribuzione costi
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ies_idcserie { get; set; }

    /// <summary>
    /// ID progetto riga distribuzione costi
    /// </summary>
    public int? ies_idcidproj { get; set; }

    /// <summary>
    /// Versione riga distribuzione costi
    /// </summary>
    public int? ies_idcvers { get; set; }

    /// <summary>
    /// ID riga univoco per progetto riga distribuzione costi
    /// </summary>
    public int? ies_idcivmid { get; set; }

    /// <summary>
    /// ID progressivo univoco per ditta riga distribuzione costi
    /// </summary>
    public int? ies_idcprogr { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ies_mmtipork { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short? ies_mmanno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ies_mmserie { get; set; }

    /// <summary>
    /// Numero documento
    /// </summary>
    public int? ies_mmnumdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int? ies_mmriga { get; set; }

    /// <summary>
    /// cod (id) attività consuntivata di commessa
    /// </summary>
    public int? ies_accodattc { get; set; }

    /// <summary>
    /// Data di consuntivazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ies_datcons { get; set; }

    /// <summary>
    /// Codice tipo attività/contatto (max 99)
    /// </summary>
    public int ies_codtaco { get; set; }

    /// <summary>
    /// Descrizione consuntivazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ies_oggetto { get; set; } = null!;

    /// <summary>
    /// &apos;D&apos;=Costo/&apos;A&apos;=Storno di costo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ies_segno { get; set; } = null!;

    /// <summary>
    /// Quantità eseguita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ies_qtamat { get; set; }

    /// <summary>
    /// Costo dell&apos;eseguito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ies_costomat { get; set; }

    /// <summary>
    /// Codice operaio
    /// </summary>
    public short? ies_codcope { get; set; }

    /// <summary>
    /// Quantità eseguita dall&apos;operaio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ies_qtaope { get; set; }

    /// <summary>
    /// Costo unitario dell&apos;operaio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ies_costoope { get; set; }

    /// <summary>
    /// Totale riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? ies_totriga { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ies_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ies_ultagg { get; set; }

    /// <summary>
    /// Codice operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ies_opnome { get; set; }

    /// <summary>
    /// Progressivo riga di PN di CA
    /// </summary>
    public int ies_paprogr { get; set; }
}
