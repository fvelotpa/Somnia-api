using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici concessione
/// </summary>
[Table("tabconc")]
public partial class tabconc
{
    /// <summary>
    /// Codice concessione
    /// </summary>
    [Key]
    public short tb_codconc { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desconc { get; set; }

    /// <summary>
    /// Descrizione aggiuntiva
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desagg { get; set; }

    /// <summary>
    /// c/to corrente postale concessione
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_ccpcon { get; set; }

    /// <summary>
    /// c/to corrente postale ai fini ici
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? tb_ccpici { get; set; }

    /// <summary>
    /// codice concessione effettivo (se &lt;&gt; da codice concessione)
    /// </summary>
    public short tb_codeff { get; set; }
}
