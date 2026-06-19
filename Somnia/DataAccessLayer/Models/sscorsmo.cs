using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Moduli certificati dai Corsi (SS)
/// </summary>
[PrimaryKey("codditt", "com_codssco", "com_codsspr", "com_codssmo")]
[Table("sscorsmo")]
public partial class sscorsmo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Corso
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string com_codssco { get; set; } = null!;

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string com_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. modulo
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string com_codssmo { get; set; } = null!;
}
