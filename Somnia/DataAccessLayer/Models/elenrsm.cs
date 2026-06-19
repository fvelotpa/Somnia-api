using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Estremi elenchi import/export (RSM)
/// </summary>
[PrimaryKey("codditt", "sm_tpel", "sm_anno", "sm_numel", "sm_tipmerce", "sm_tipocess")]
[Table("elenrsm")]
public partial class elenrsm
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo elenco (della tab. tabsmel)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sm_tpel { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short sm_anno { get; set; }

    /// <summary>
    /// Numero elenco (interno)
    /// </summary>
    [Key]
    public short sm_numel { get; set; }

    /// <summary>
    /// tipo merce
    /// </summary>
    [Key]
    public short sm_tipmerce { get; set; }

    /// <summary>
    /// tipo cessione (solo per le esportazioni)
    /// </summary>
    [Key]
    public short sm_tipocess { get; set; }

    /// <summary>
    /// data elaborazione/stampa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sm_dataelab { get; set; }

    /// <summary>
    /// n. documento attribuito dall&apos;ufficio trib.
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string? sm_numeluff { get; set; }

    /// <summary>
    /// Data presentazione ufficio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sm_datapresuff { get; set; }

    /// <summary>
    /// Data ultima registrazione pn
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sm_dtulele { get; set; }

    /// <summary>
    /// Numero ultima registrazione pn
    /// </summary>
    public int sm_numulele { get; set; }

    /// <summary>
    /// Con IVA S/N (solo per export)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sm_coniva { get; set; } = null!;

    /// <summary>
    /// descrizione/note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sm_descr { get; set; }

    /// <summary>
    /// tipo elenco  (tabella tabsmel)
    /// </summary>
    public short sm_tipelen { get; set; }
}
