using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizzazione parcellazione
/// </summary>
[Table("tabpepa")]
public partial class tabpepa
{
    /// <summary>
    /// Cod. (1 per prof. 2 per le imprese)
    /// </summary>
    [Key]
    public short tb_codpepa { get; set; }

    /// <summary>
    /// caus. emiss. fattura/parcella non inc.
    /// </summary>
    public short tb_cauemft { get; set; }

    public short tb_cauemftinc { get; set; }

    /// <summary>
    /// caus. emiss nota accredito a storno fatt
    /// </summary>
    public short tb_caunoacsf { get; set; }

    /// <summary>
    /// caus. emiss nota accredito success.
    /// </summary>
    public short tb_caunoac { get; set; }

    /// <summary>
    /// Causale emissione corrispettivi (fatture a privati, incassate)
    /// </summary>
    public short tb_caucorr { get; set; }

    /// <summary>
    /// causale emissione fatt. esigibilità differita
    /// </summary>
    public short tb_cauemfs { get; set; }

    /// <summary>
    /// caus. emiss nota accredito ad esig. differita (storno fatt)
    /// </summary>
    public short tb_caunoaf { get; set; }

    /// <summary>
    /// Causale incasso fattura
    /// </summary>
    public short tb_cauinc { get; set; }

    /// <summary>
    /// Cod. iva escl art 15
    /// </summary>
    public short tb_iva15 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 1
    /// </summary>
    public short tb_ivainc { get; set; }

    /// <summary>
    /// Controp. ENASARCO, credito (**) (altriprev)
    /// </summary>
    public short tb_vtipobf { get; set; }

    /// <summary>
    /// Controp. testata doc. emessi
    /// </summary>
    public short tb_vcontro { get; set; }

    /// <summary>
    /// Controp Erario c/ritenute credito (**)
    /// </summary>
    public short tb_vlistin { get; set; }

    public int tb_conclpriv { get; set; }

    /// <summary>
    /// Contro cassa
    /// </summary>
    public short tb_contrcas { get; set; }

    /// <summary>
    /// Conrto abbuoni attivi
    /// </summary>
    public short tb_contrabat { get; set; }

    /// <summary>
    /// Contro abbuoni passivi
    /// </summary>
    public short tb_contrabpa { get; set; }

    /// <summary>
    /// Contro rimborso spese bolli
    /// </summary>
    public short tb_contrribo { get; set; }

    /// <summary>
    /// Contro rimborso spese incasso
    /// </summary>
    public short tb_contrriin { get; set; }

    /// <summary>
    /// caus. ricevuta fattura/parcella non pag. (lato cliente studio)
    /// </summary>
    public short tb_caurcft { get; set; }

    public short tb_caurcftpag { get; set; }

    /// <summary>
    /// caus. ricevuta nota accredito a storno fatt  (lato cliente studio)
    /// </summary>
    public short tb_caurcnasf { get; set; }

    /// <summary>
    /// caus. ricevuta nota accredito success. (lato cliente studio)
    /// </summary>
    public short tb_caurcna { get; set; }

    /// <summary>
    /// causale ricevuta fatt. esigibilità differita (lato cliente studio)
    /// </summary>
    public short tb_caurcfted { get; set; }

    /// <summary>
    /// caus. ricevuta nota accredito ad esig. differita (storno fatt) (lato cliente studio)
    /// </summary>
    public short tb_caurcnaed { get; set; }

    /// <summary>
    /// Causale pagamento  fattura (lato cliente studio)
    /// </summary>
    public short tb_caupag { get; set; }

    /// <summary>
    /// Contro  spese bolli (lato cliente studio)
    /// </summary>
    public short tb_acontrribo { get; set; }

    /// <summary>
    /// Contro  spese incasso (lato cliente studio)
    /// </summary>
    public short tb_acontrriin { get; set; }

    /// <summary>
    /// caus. emiss. notula
    /// </summary>
    public short tb_cauemnt { get; set; }

    /// <summary>
    /// Data fine validità cod. iva  rimborso spese accessorie scaglione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinivainc2 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 2
    /// </summary>
    public short tb_ivainc2 { get; set; }

    /// <summary>
    /// Data fine validità cod. iva  rimborso spese accessorie scaglione 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinivainc3 { get; set; }

    /// <summary>
    /// Cod. iva rimborso spese accessorie scaglione 3
    /// </summary>
    public short tb_ivainc3 { get; set; }
}
