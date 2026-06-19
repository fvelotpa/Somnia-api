using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Valori combo privacy
/// </summary>
[PrimaryKey("pv_coddef", "pv_valcombo")]
[Table("privacyval")]
public partial class privacyval
{
    /// <summary>
    /// Codice combo privacy 1-6 
    /// </summary>
    [Key]
    public short pv_coddef { get; set; }

    /// <summary>
    /// Valore da salvare sul database associato al combo privacy
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pv_valcombo { get; set; } = null!;

    /// <summary>
    /// Descrizione da mostrare nel combo privacy
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string pv_descombo { get; set; } = null!;
}
