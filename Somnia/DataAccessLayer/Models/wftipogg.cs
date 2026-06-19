using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("wftipogg")]
public partial class wftipogg
{
    /// <summary>
    /// Nome della tipologia di oggetto gestionale
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string wft_tipogg { get; set; } = null!;

    /// <summary>
    /// Descrizione della tipologia di oggetto gestionale
    /// </summary>
    [StringLength(250)]
    [Unicode(false)]
    public string wft_descrizione { get; set; } = null!;

    /// <summary>
    /// Nome dell&apos;oggetto gestionale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string wft_nomogg { get; set; } = null!;
}
