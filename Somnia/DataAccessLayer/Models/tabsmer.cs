using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella classi merceologiche
/// </summary>
[Table("tabsmer")]
public partial class tabsmer
{
    /// <summary>
    /// Codice settore merceologico
    /// </summary>
    [Key]
    public int tb_codsmer { get; set; }

    /// <summary>
    /// Descrizione della classe
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_dessmer { get; set; } = null!;
}
