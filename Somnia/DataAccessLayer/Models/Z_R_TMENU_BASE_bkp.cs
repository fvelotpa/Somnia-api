using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_TMENU_BASE_bkp")]
public partial class Z_R_TMENU_BASE_bkp
{
    public int idmenu { get; set; }

    public int? idpadre { get; set; }

    public string? nome_menu { get; set; }

    public string? form { get; set; }

    public int? ordine { get; set; }

    public int? Classe { get; set; }
}
