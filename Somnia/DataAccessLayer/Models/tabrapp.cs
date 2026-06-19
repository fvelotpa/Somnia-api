using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codice carica rapprersentanti
/// </summary>
[PrimaryKey("tb_codrapp", "tb_anno")]
[Table("tabrapp")]
public partial class tabrapp
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codrapp { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desrapp { get; set; }

    /// <summary>
    /// Codice carica per stampa 770
    /// </summary>
    public short tb_carsos { get; set; }

    /// <summary>
    /// Codice carica per stampa 750/760/AA7/AA9
    /// </summary>
    public short tb_cardic { get; set; }
}
