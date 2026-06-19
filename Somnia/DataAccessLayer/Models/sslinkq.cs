using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// quesiti soluzioni - link molti a molti (ss)
/// </summary>
[PrimaryKey("li_progr", "li_codsolu", "codditt")]
[Index("li_codsolu", Name = "sslinkqs_keysec")]
[Index("li_progr", Name = "sslinkqs_keyter")]
public partial class sslinkq
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int li_progr { get; set; }

    /// <summary>
    /// cod. della soluzione
    /// </summary>
    [Key]
    public int li_codsolu { get; set; }
}
