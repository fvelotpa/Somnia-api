using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella forme giuridiche sezione ordinaria R.I.
/// </summary>
[Table("tabcfgo")]
public partial class tabcfgo
{
    /// <summary>
    /// Codice forma giuridica ordinaria
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcfgo { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_descfgo { get; set; } = null!;
}
