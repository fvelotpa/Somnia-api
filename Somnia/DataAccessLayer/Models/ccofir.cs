using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella con dati dei firmatari per pratiche CCIAA
/// </summary>
[PrimaryKey("codditt", "ccf_anno", "ccf_proga", "ccf_progf")]
[Table("ccofir")]
public partial class ccofir
{
    /// <summary>
    /// Codice Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ccf_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short ccf_proga { get; set; }

    /// <summary>
    /// Progressivo firmatario
    /// </summary>
    [Key]
    public short ccf_progf { get; set; }

    /// <summary>
    /// Cognome
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string ccf_cog { get; set; } = null!;

    /// <summary>
    /// Nome
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string ccf_nom { get; set; } = null!;

    /// <summary>
    /// Estremi dicumento di identità
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string ccf_fir { get; set; } = null!;

    /// <summary>
    /// Titolo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ccf_tit { get; set; } = null!;
}
