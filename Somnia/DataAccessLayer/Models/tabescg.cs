using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Esercizi contabili a lvello di gruppo
/// </summary>
[Table("tabescg")]
public partial class tabescg
{
    /// <summary>
    /// Cod. ident. esercizio contabile gruppo aziende
    /// </summary>
    [Key]
    public short tb_codescg { get; set; }

    /// <summary>
    /// Descrizione esercizio contabile gruppo aziende
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desescg { get; set; }

    /// <summary>
    /// data inizio esercizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtineser { get; set; }

    /// <summary>
    /// data fine esercizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtfieser { get; set; }

    /// <summary>
    /// cod gruppoo aziende a cui si applica
    /// </summary>
    public short tb_codgrua { get; set; }
}
