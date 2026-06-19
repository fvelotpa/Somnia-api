using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("tabwftm")]
public partial class tabwftm
{
    /// <summary>
    /// Codice mail
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string tb_codwftm { get; set; } = null!;

    /// <summary>
    /// Descrizione e oggetto della mail
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_deswftm { get; set; } = null!;

    /// <summary>
    /// Testo della mail
    /// </summary>
    [Unicode(false)]
    public string tb_testo { get; set; } = null!;

    /// <summary>
    /// Flag per determinare se inserire le info del task in automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_taskinfo { get; set; } = null!;

    /// <summary>
    /// Flag per determinare se inserire le info dell&apos;oggetto gestionale in automatico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ogginfo { get; set; } = null!;
}
