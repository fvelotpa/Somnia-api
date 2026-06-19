using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Note autorizzative
/// </summary>
[Table("tabnaut")]
public partial class tabnaut
{
    /// <summary>
    /// Codice Note autorizzative
    /// </summary>
    [Key]
    public short tb_codnaut { get; set; }

    /// <summary>
    /// DescrizioneNote autorizzative
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? tb_desnaut { get; set; }

    /// <summary>
    /// Pagabile S=si N=no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flpagab { get; set; } = null!;

    /// <summary>
    /// priorità nei pagamenti
    /// </summary>
    public short tb_priorita { get; set; }
}
