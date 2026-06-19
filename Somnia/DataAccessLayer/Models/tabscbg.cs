using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Schema Budget CA2, gruppi/sezioni
/// </summary>
[Table("tabscbg")]
public partial class tabscbg
{
    /// <summary>
    /// id sezione / gruppo budget
    /// </summary>
    [Key]
    public short tb_codscbg { get; set; }

    /// <summary>
    /// descrizione gruppo budget
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_desscbg { get; set; } = null!;

    /// <summary>
    /// ordinamento di visualizz.
    /// </summary>
    public short tb_ordin { get; set; }
}
