using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schemi di commessa testate
/// </summary>
[PrimaryKey("scp_tipork", "scp_progr", "codditt")]
[Table("scptest")]
public partial class scptest
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo record:  S=schema di comm
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string scp_tipork { get; set; } = null!;

    /// <summary>
    /// Id. dello schema di prev.
    /// </summary>
    [Key]
    public int scp_progr { get; set; }

    /// <summary>
    /// Tipo commessa
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string scp_codtcom { get; set; } = null!;

    /// <summary>
    /// Cod. Cliente (solo per contratti quadro)
    /// </summary>
    public int scp_conto { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scp_descr { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? scp_note { get; set; }

    /// <summary>
    /// Data aggiornamento (o inizio validità)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime scp_datagg { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime scp_datscad { get; set; }

    /// <summary>
    /// data ora creazione/modifica record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime scp_ultagg { get; set; }

    /// <summary>
    /// Nome utente creatore/modificatore del record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? scp_opnome { get; set; }

    /// <summary>
    /// Sigla alfanum. identificativa dello schema
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string scp_sigla { get; set; } = null!;

    /// <summary>
    /// Versione dello schema (relativo alla sigla alfanumerica)
    /// </summary>
    public short scp_vers { get; set; }

    [InverseProperty("scptest")]
    public virtual ICollection<scpmov> scpmovs { get; set; } = new List<scpmov>();
}
