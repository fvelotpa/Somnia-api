using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "idc_anno", "idc_serie", "idc_idproj", "idc_vers", "idc_ivmid", "idc_progr")]
[Table("imdistrc")]
[Index("codditt", "idc_anno", "idc_serie", "idc_idproj", "idc_vers", "idc_terzi", Name = "IMDISTRC_key4")]
[Index("idc_mmtipork", "idc_mmanno", "idc_mmserie", "idc_mmnumdoc", "idc_mmriga", Name = "IMDISTRIC_Key2")]
[Index("idc_accodattc", Name = "IMDISTRIC_Key3")]
public partial class imdistrc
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
    public short idc_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string idc_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int idc_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int idc_vers { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    [Key]
    public int idc_ivmid { get; set; }

    /// <summary>
    /// ID progressivo univoco per ditta
    /// </summary>
    [Key]
    public int idc_progr { get; set; }

    /// <summary>
    /// Indica se è un servizio in conto terzi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string idc_terzi { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string idc_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short idc_mmanno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string idc_mmserie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int idc_mmnumdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    public int idc_mmriga { get; set; }

    /// <summary>
    /// cod (id) attività consuntivata di commessa
    /// </summary>
    public int idc_accodattc { get; set; }

    /// <summary>
    /// Data di consuntivazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime idc_datcons { get; set; }

    /// <summary>
    /// Descrizione consuntivazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string idc_oggetto { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? idc_note { get; set; }

    /// <summary>
    /// &apos;D&apos;=Costo/&apos;A&apos;=Storno di costo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string idc_segno { get; set; } = null!;

    /// <summary>
    /// Quantità eseguita
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? idc_qtamat { get; set; }

    /// <summary>
    /// Costo dell&apos;eseguito
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? idc_costomat { get; set; }

    /// <summary>
    /// Codice operaio
    /// </summary>
    public short? idc_codcope { get; set; }

    /// <summary>
    /// Quantità eseguita dall&apos;operaio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? idc_qtaope { get; set; }

    /// <summary>
    /// Costo unitario dell&apos;operaio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? idc_costoope { get; set; }

    /// <summary>
    /// Totale riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal idc_totriga { get; set; }

    /// <summary>
    /// Riga consuntivata in dettaglio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string idc_cons { get; set; } = null!;

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? idc_ultagg { get; set; }

    /// <summary>
    /// Codice operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? idc_opnome { get; set; }

    /// <summary>
    /// Progressivo riga di PN di CA
    /// </summary>
    public int idc_paprogr { get; set; }
}
