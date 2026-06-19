using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati fiscali aggiuntivi dei comuni
/// </summary>
[Table("tabdcag")]
public partial class tabdcag
{
    /// <summary>
    /// Cod. Comune (cod. fisc)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_coddcag { get; set; } = null!;

    /// <summary>
    /// Codice comune per tariffa catastale
    /// </summary>
    public short tb_agcdtar { get; set; }

    /// <summary>
    /// Codice concessione
    /// </summary>
    public short tb_agcdcon { get; set; }

    /// <summary>
    /// Codice ufficio unico
    /// </summary>
    public short tb_agcdunic { get; set; }
}
