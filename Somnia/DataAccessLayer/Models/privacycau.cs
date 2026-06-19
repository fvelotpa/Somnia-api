using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali movimentazione privacy
/// </summary>
[Table("privacycau")]
public partial class privacycau
{
    /// <summary>
    /// Codice causale
    /// </summary>
    [Key]
    public short pc_codice { get; set; }

    /// <summary>
    /// Descrizione causale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string pc_descr { get; set; } = null!;

    /// <summary>
    /// Codice combo privacy (1-6)
    /// </summary>
    public short pc_coddef { get; set; }

    /// <summary>
    /// Valore da assegnare al combo privacy
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pc_codval { get; set; } = null!;
}
