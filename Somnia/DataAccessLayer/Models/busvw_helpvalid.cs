using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_helpvalid
{
    [StringLength(30)]
    [Unicode(false)]
    public string matricola { get; set; } = null!;
}
