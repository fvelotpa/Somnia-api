using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRT_M_K_TipiKanBan")]
public partial class ZRT_M_K_TipiKanBan
{
    [Key]
    public int codtipo { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }
}
