using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizz. acquisti
/// </summary>
[Table("tabpeac")]
public partial class tabpeac
{
    /// <summary>
    /// Cod (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpeac { get; set; }

    /// <summary>
    /// Causale ric. fattura
    /// </summary>
    public short tb_caurcft { get; set; }

    /// <summary>
    /// Causale ric. nota di accredito
    /// </summary>
    public short tb_caurcna { get; set; }

    /// <summary>
    /// Causale pagamento
    /// </summary>
    public short tb_caupag { get; set; }

    /// <summary>
    /// Cod. iva escl. art. 15
    /// </summary>
    public short tb_aiva15 { get; set; }

    /// <summary>
    /// Cod. iva spese incassi e accessorie scaglione 1
    /// </summary>
    public short tb_aivainc { get; set; }

    /// <summary>
    /// Conto cassa
    /// </summary>
    public int tb_aconcas { get; set; }

    /// <summary>
    /// Conto abbuoni attivi
    /// </summary>
    public int tb_aconabat { get; set; }

    /// <summary>
    /// Conto abbuoni passivi
    /// </summary>
    public int tb_aconabpa { get; set; }

    /// <summary>
    /// Conto omaggi (ricavi)
    /// </summary>
    public int tb_aconomag { get; set; }

    /// <summary>
    /// Conto spese bolli
    /// </summary>
    public int tb_aconribo { get; set; }

    /// <summary>
    /// Conto spese incasso
    /// </summary>
    public int tb_aconriin { get; set; }

    /// <summary>
    /// Conto spese accessorie (trasp + imballi)
    /// </summary>
    public int tb_aconriac { get; set; }

    /// <summary>
    /// Tipo bolla-fattura di default
    /// </summary>
    public short tb_atipobf { get; set; }

    /// <summary>
    /// Contropartita testata doc. ricevuti
    /// </summary>
    public short tb_acontro { get; set; }

    /// <summary>
    /// Magazzino testata doc. ricevuti
    /// </summary>
    public short tb_amagazz { get; set; }

    /// <summary>
    /// caus. magazzino testata doc. ricevuti
    /// </summary>
    public short tb_acaumag { get; set; }

    /// <summary>
    /// Listino
    /// </summary>
    public short tb_alistin { get; set; }

    /// <summary>
    /// Scorporo S/N testata doc ricevuti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ascorpo { get; set; } = null!;

    public int tb_aconcauz { get; set; }

    /// <summary>
    /// Causale storno omaggi da fornit.
    /// </summary>
    public short tb_caustomac { get; set; }

    /// <summary>
    /// Causale scarico produzione
    /// </summary>
    public short tb_causcapro { get; set; }

    /// <summary>
    /// Listino costo standard
    /// </summary>
    public short tb_listcstd { get; set; }

    /// <summary>
    /// Caus. ric. fattura Intracom
    /// </summary>
    public short tb_caurcftcee { get; set; }

    /// <summary>
    /// Controp. Diff attive di conv.
    /// </summary>
    public short tb_ccdaconv { get; set; }

    /// <summary>
    /// Controp. Diff pass. di conv.
    /// </summary>
    public short tb_ccdfconv { get; set; }

    /// <summary>
    /// Contro cassa
    /// </summary>
    public short tb_acontrcas { get; set; }

    /// <summary>
    /// Contro abbuoni attivi
    /// </summary>
    public short tb_acontrabat { get; set; }

    /// <summary>
    /// Contro abbuoni passivi
    /// </summary>
    public short tb_acontrabpa { get; set; }

    /// <summary>
    /// Contro omaggi (ricavi)
    /// </summary>
    public short tb_acontromag { get; set; }

    /// <summary>
    /// Contro spese bolli
    /// </summary>
    public short tb_acontrribo { get; set; }

    /// <summary>
    /// Contro spese incasso
    /// </summary>
    public short tb_acontrriin { get; set; }

    /// <summary>
    /// Contro spese accessorie (trasp + imballi)
    /// </summary>
    public short tb_acontrriac { get; set; }

    public short tb_acontrcauz { get; set; }

    /// <summary>
    /// Conto spese imballi
    /// </summary>
    public int tb_acontimba { get; set; }

    /// <summary>
    /// Controp. spese imballi
    /// </summary>
    public short tb_acontrimba { get; set; }

    /// <summary>
    /// caus. ricevuta nota accredito cee. (non gestito per ora)
    /// </summary>
    public short tb_caurcnacee { get; set; }

    /// <summary>
    /// causale ric fatt. IVA DI CASSA---- &apos; DA QUI BUS 15/2010
    /// </summary>
    public short tb_caurcfic { get; set; }

    /// <summary>
    /// caus. ric nota accredito IVA DI CASSA--- &apos; DA QUI BUS15/2010
    /// </summary>
    public short tb_caurcaic { get; set; }

    /// <summary>
    /// causale ric. fatt. reverse charge
    /// </summary>
    public short tb_caurcfrc { get; set; }

    /// <summary>
    /// causale ric. nota accredito reverse charge
    /// </summary>
    public short tb_caurcarc { get; set; }

    /// <summary>
    /// Causale ric. fattura extracee (genera un movimento di CG senza movimentare l&apos;IVA)
    /// </summary>
    public short tb_caurcftextrc { get; set; }

    /// <summary>
    /// Causale ric. nota di accredito (genera un movimento di CG senza movimentare l&apos;IVA)
    /// </summary>
    public short tb_caurcnextrc { get; set; }

    /// <summary>
    /// Data fine validità cod. iva spese incassi e accessorie scaglione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_adatfinivainc2 { get; set; }

    /// <summary>
    /// Cod. iva spese incassi e accessorie scaglione 2
    /// </summary>
    public short tb_aivainc2 { get; set; }

    /// <summary>
    /// Data fine validità cod. iva spese incassi e accessorie scaglione 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_adatfinivainc3 { get; set; }

    /// <summary>
    /// Cod. iva spese incassi e accessorie scaglione 3
    /// </summary>
    public short tb_aivainc3 { get; set; }

    /// <summary>
    /// causale ricevuta fatt. esigibilità differita
    /// </summary>
    public short tb_caurcfs { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per NOTE DI ACCRED RICEVUTE
    /// </summary>
    public short tb_tipobfrkj { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per FATTURE IMMEDIATE RICEVUTE
    /// </summary>
    public short tb_tipobfrkl { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per DDT RICEVUTI
    /// </summary>
    public short tb_tipobfrkm { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per CARICHI DA PRODUZIONE
    /// </summary>
    public short tb_tipobfrkt { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per ordini fornitore/ordini fornitore aperti
    /// </summary>
    public short tb_tipobfrko { get; set; }

    /// <summary>
    /// Tipo bolla-fattura per ordini di produzione
    /// </summary>
    public short tb_tipobfrkh { get; set; }

    /// <summary>
    /// soglia (importo) al di sotto dei quali per gli omaggi si deve utilizzare tb_aconomag2 al posto di tb_aconomag (gli attuali 50,00 euro)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_asogliaomag { get; set; }

    /// <summary>
    /// Conto omaggi (ricavi) da usare se importo omaggi minore di tb_asogliaomag
    /// </summary>
    public int tb_aconomag2 { get; set; }

    /// <summary>
    /// Contro omaggi (ricavi)  da usare se importo omaggi minore di tb_sogliaomag
    /// </summary>
    public short tb_acontromag2 { get; set; }
}
